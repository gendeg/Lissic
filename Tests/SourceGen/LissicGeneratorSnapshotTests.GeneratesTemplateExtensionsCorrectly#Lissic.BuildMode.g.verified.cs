//HintName: Lissic.BuildMode.g.cs
#nullable enable
#pragma warning disable CA2255 // ModuleInitializer is intended here: it records the consumer's build mode (e.g. debug vs release)
namespace Lissic;

internal static class Lissic_BuildMode
{
    [global::System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Initialize()
    {
#if DEBUG
        global::Lissic.LissicConfigurator.MarkDebugBuild();
#endif
    }
}