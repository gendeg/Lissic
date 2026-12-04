//HintName: Lissic.WelcomeMessage.g.cs
#nullable enable
using Lissic;
using Lissic.Tools;
using System;
using System.Buffers;

namespace Tests.FakeSpace;

public partial class Templates { 
/// <summary>
/// WelcomeMessage has the following properties:<br/>
/// - VariableValue Name (required) <br/>
/// - VariableValue City<br/>
/// - PartValue thingPart (required) <br/>
/// - LoopValue itemsForLoop (required) <br/>
/// - VariableValue testVal (required) <br/>
/// - VariableValue testVal2 (required) <br/>
/// - BranchValue farewellType (required) <br/>
/// </summary>
public partial class WelcomeMessage : LissicTemplate
{
    public required VariableValue Name { get; set; }
    public VariableValue City { get; set; }
    public required PartValue thingPart { get; set; }
    public required LoopValue itemsForLoop { get; set; }
    public required VariableValue testVal { get; set; }
    public required VariableValue testVal2 { get; set; }
    public required BranchValue farewellType { get; set; }
    private static readonly string[] _args_Name = ["10", "left"];
    private static readonly string[] _args_City = ["trim"];

    public override string Get_BranchKey(ReadOnlySpan<char> keyName) => keyName switch
    {
        "farewellType" => this.farewellType.Key,
        _ => ""
    };

    public override LoopValue? Get_Loop(ReadOnlySpan<char> name)
    {
        switch (name)
        {
            case "itemsForLoop": return this.itemsForLoop;
            default: return null;
        }
    }

    public override LissicTemplate? Get_Part(ReadOnlySpan<char> name) => name switch
    {
        "thingPart" => this.thingPart.Template,
        _ => null
    };

    public override string? Get_VariableString(ReadOnlySpan<char> name)
    {
        switch (name)
        {
            case "Name":
            {
                if (this.Name.IsEmpty) return string.Empty;
                using PooledByteWriter buffer = new();
                global::Tests.Formatters.PadFormatter.Format(this.Name, buffer, _args_Name);
                return buffer.GetString();
            }
            case "City":
            {
                if (this.City.IsEmpty) return string.Empty;
                using PooledByteWriter buffer = new();
                global::Tests.Formatters.LowerFormatter.Format(this.City, buffer, _args_City);
                return buffer.GetString();
            }
            case "testVal": return this.testVal.ToString();
            case "testVal2": return this.testVal2.ToString();
            default: return null;
        }
    }

    public override bool Get_VariableUtf8(ReadOnlySpan<char> name, out ReadOnlySpan<byte> utf8)
    {
        switch (name)
        {
            case "testVal": if (this.testVal.Kind == global::Lissic.VariableValueType.Utf8Text) { utf8 = this.testVal.AsUtf8Text(); return true; } break;
            case "testVal2": if (this.testVal2.Kind == global::Lissic.VariableValueType.Utf8Text) { utf8 = this.testVal2.AsUtf8Text(); return true; } break;
            default: break;
        }
        utf8 = default;
        return false;
    }

    public override int Stream_Variable(ReadOnlySpan<char> variableName, IBufferWriter<byte> writer)
    {
        switch (variableName)
        {
            case "Name": if (this.Name.IsEmpty) return -1; return global::Tests.Formatters.PadFormatter.Format(this.Name, writer, _args_Name);
            case "City": if (this.City.IsEmpty) return -1; return global::Tests.Formatters.LowerFormatter.Format(this.City, writer, _args_City);
            case "testVal": if (this.testVal.IsEmpty) return -1; return this.testVal.WriteTo(writer);
            case "testVal2": if (this.testVal2.IsEmpty) return -1; return this.testVal2.WriteTo(writer);
            default: return -1;
        }
    }
}
}
