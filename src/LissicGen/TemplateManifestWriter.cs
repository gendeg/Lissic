using System.Text;

namespace LissicGen;


internal static class TemplateManifestSourceWriter
{
    const string ServiceCollectionExtensionsSource = """
    public static class ServiceCollectionExtensions
    {
        public static async Task<IServiceCollection> AddLissicAsync(this IServiceCollection services, Action<LissicOptions>? configureAction = null)
        {
            LissicOptions options = new();
            configureAction?.Invoke(options);
            return await AddLissicAsync(services, options);
        }

        public static async Task<IServiceCollection> AddLissicAsync(this IServiceCollection services, LissicOptions options)
        {
            if (!LissicConfigurator.IsInitialized)
                LissicConfigurator.SetOptions(options);

            Lissic_FilterRegistration.Register();

            TemplateCache templateCache = new();
            await templateCache.Initialize(new TemplateManifest());

            services.AddSingleton(templateCache);
            if (options.RegisterAsTransient)
            {
                services.AddTransient<ILissicProcessor, LissicProcessor>();
                services.AddTransient<LissicProcessor>();
            }
            else
            {
                services.AddScoped<ILissicProcessor, LissicProcessor>();
                services.AddScoped<LissicProcessor>();
            }

            return services;
        }
    }
""";


    public static string Generate(TemplateRecord[] manifestLog, string templateRoot, string templateSourceRoot)
    {
        if (manifestLog.Length == 0)
            return $$"""
#nullable enable
using Lissic.Parsing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Lissic;

public sealed partial class TemplateManifest : ITemplateManifest
{
    public int Count => 0;

    public TemplateEntry Get(int index)
    {
        throw new ArgumentOutOfRangeException(nameof(index));
    }

    public string TemplateRoot => @"{{templateRoot}}";
    public string TemplateSourceRoot => @"{{templateSourceRoot}}";
}

{{ServiceCollectionExtensionsSource}}
""";

        StringBuilder sb = new();

        sb.Append($$"""
#nullable enable
using Lissic.Parsing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Lissic
{
    public sealed partial class TemplateManifest : ITemplateManifest
    {
        public int Count => {{manifestLog.Length}};

        public TemplateEntry Get(int index) => index switch
        {

""");

        for (int i = 0; i < manifestLog.Length; i++)
        {
            TemplateRecord template = manifestLog[i];
            sb.AppendLine($"            {i} => new(TemplateKind.{(template.Type == TemplateType.Path ? "File" : "Literal")}, @\"{template.Content.Replace("\"", "\"\"")}\", \"{template.ClassName}\"),");
        }

        sb.Append($$"""
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };

        public string TemplateRoot => @"{{templateRoot}}";
        public string TemplateSourceRoot => @"{{templateSourceRoot}}";
    }

{{ServiceCollectionExtensionsSource}}
}

""");

        for (int i = 0; i < manifestLog.Length; i++)
        {
            TemplateRecord template = manifestLog[i];
            string visibility = LissicGenUtils.GetVisibility(template.TargetClass);
            bool hasNamespace = template.Namespace.Length > 0;
            string namespaceOpen = hasNamespace ? $"namespace {template.Namespace}\n{{" : "";
            string namespaceClose = hasNamespace ? "}" : "";

            sb.Append($$"""

{{namespaceOpen}}{{TemplateSourceWriter.GetParentHeader(template)}}
    {{visibility}} partial class {{template.ClassName}}
    {
        public override int Template_Index => {{i}};
    }
{{TemplateSourceWriter.GetParentFooter(template)}}{{namespaceClose}}

""");
        }

        return sb.ToString();
    }
}
