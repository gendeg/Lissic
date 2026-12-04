using System.Buffers;
using System.Text;
using Lissic;
using Lissic.AotTests;
using Microsoft.Extensions.DependencyInjection;

// Each check renders a template and compares it with the output the JIT-compiled library produces.
// Exit code 0 means every check passed under the current runtime (Native AOT when published).

int failures = 0;

ServiceCollection services = new();
await services.AddLissicAsync(options =>
{
    options.EnableCycleDetection = true;
    options.UnknownTagDebugMode = UnknownTagDebugMode.InsertErrorText;
});
using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
using IServiceScope scope = provider.CreateScope();
LissicProcessor processor = scope.ServiceProvider.GetRequiredService<LissicProcessor>();
ILissicProcessor processorInterface = scope.ServiceProvider.GetRequiredService<ILissicProcessor>();

Check("Value kinds", "text|42|9000000000|2.5|1.25|True|x|bytes", () => processor.RenderToString(new ValueKinds
{
    text = "text",
    number = 42,
    big = 9_000_000_000L,
    ratio = 2.5,
    price = 1.25m,
    flag = true,
    letter = 'x',
    utf8 = "bytes"u8.ToArray()
}));

// The unit tests run on .NET 10 only; this runs the number fast paths on .NET 8 (and under Native AOT)
Check("Number kinds", "-42|0.5|999999999999999|1E+17|-0|20.00|0.0000001|-4094|8210|-170141183460469231731687303715884105728",
    () => processor.RenderToString(new NumberKinds
    {
        wholeFloat = -42f,
        fractionFloat = 0.5f,
        wholeDouble = 999_999_999_999_999d,
        bigDouble = 1e17,
        negativeZero = -0d,
        money = 20.00m,
        tiny = 0.0000001m,
        wholeHalf = (Half)(-4094f),
        roundedHalf = (Half)8208f,
        huge = Int128.MinValue
    }));

Check("Optional variable", "Hello, Ann!", () => processor.RenderToString(new OptionalVariable { name = "Ann" }));

// Path templates are read from disk next to the executable at startup
Check("Path template", "Greetings, Ann!", () => processor.RenderToString(new PathGreeting { name = "Ann" }));

Check("Part", "<p>Greetings, Bo!</p>", () => processor.RenderToString(new PartHost { body = new PathGreeting { name = "Bo" } }));

Check("Loop with mixed templates", "Items: [1] [two]Greetings, Cy!", () => processor.RenderToString(new LoopHost
{
    items = new List<LissicTemplate> { new LoopItem { value = 1 }, new LoopItem { value = "two" }, new PathGreeting { name = "Cy" } }
}));

Check("Branch literal", "Gold member", () => processor.RenderToString(new BranchHost { tier = "gold", perk = default, name = "Di" }));
Check("Branch part", "Greetings, Di!", () => processor.RenderToString(new BranchHost { tier = "silver", perk = new PathGreeting { name = "Di" }, name = "Di" }));
Check("Branch default", "DI", () => processor.RenderToString(new BranchHost { tier = "bronze", perk = default, name = "Di" }));

Check("Built-in filters", "BANAN!|&#x3C;b>|  bonono  ", () => processor.RenderToString(new BuiltInFilters
{
    text = "  banana  ",
    html = "<b>"
}));

Check("Custom filter", "tolA", () => processor.RenderToString(new CustomFilterHost { word = "Alot" }));

Check("Formatters", "2024-06-26 #00FF", () => processor.RenderToString(new Formatters
{
    date = new DateTimeOffset(2024, 6, 26, 0, 0, 0, TimeSpan.Zero),
    code = 255
}));

Check("RenderToBuffer via ILissicProcessor", "Hello, Ed!", () =>
{
    ArrayBufferWriter<byte> buffer = new();
    processorInterface.RenderToBuffer(new OptionalVariable { name = "Ed" }, buffer);
    return Encoding.UTF8.GetString(buffer.WrittenSpan);
});

// The generated module initializer must report this app's build configuration, so debug handling
// (InsertErrorText, set above) only applies to Debug builds
#if DEBUG
Check("Debug gate", "True [<!-- ERROR: Missing value for variable 'missing' -->]",
    () => $"{LissicConfigurator.IsDebugBuild} {processor.RenderToString(new MissingVariable { missing = default })}");
#else
Check("Debug gate", "False []",
    () => $"{LissicConfigurator.IsDebugBuild} {processor.RenderToString(new MissingVariable { missing = default })}");
#endif

Check("Cycle detection", "TemplateRenderException: Cycle detected: Template of type SelfCycle is already being processed.", () =>
{
    SelfCycle cycle = new() { self = default };
    cycle.self = cycle;
    try
    {
        return processor.RenderToString(cycle);
    }
    catch (TemplateRenderException ex)
    {
        return $"{nameof(TemplateRenderException)}: {ex.Message}";
    }
});

Console.WriteLine(failures == 0 ? "All AOT checks passed." : $"{failures} AOT check(s) failed.");
return failures == 0 ? 0 : 1;


void Check(string name, string expected, Func<string> render)
{
    string actual;
    try
    {
        actual = render();
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine($"FAIL {name}: threw {ex}");
        return;
    }

    if (actual == expected)
    {
        Console.WriteLine($"PASS {name}");
        return;
    }

    failures++;
    Console.WriteLine($"FAIL {name}\n  expected: {expected}\n  actual:   {actual}");
}
