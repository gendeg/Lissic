
           LLLL        IIIIIIIII    SSSSSS      SSSSSS     IIIIIIIII    CCCCCC
          LLLL        IIIIIIIII   SSSSSSSSS   SSSSSSSSS   IIIIIIIII   CCCCCCCCC
         LLLL           III      SSS         SSS            III      CCC    CC
        LLLL           III       SSSSS       SSSSS         III      CCC
       LLLL           III         SSSSS       SSSSS       III      CCC
      LLLL           III            SSS         SSS      III      CCC    CC
     LLLLLLLLL   IIIIIIIII   SSSSSSSSS   SSSSSSSSS   IIIIIIIII   CCCCCCCCC
    LLLLLLLLL   IIIIIIIII     SSSSSS      SSSSSS    IIIIIIIII     CCCCCC

### Overview

Lissic is a web and text templating engine for .NET.  It provides the following features:

- Ultra-fast: renders faster than other major .NET templating engines
- Zero allocation by default when rendering to a buffer (e.g. `HttpResponse.BodyWriter`)
- 100% AOT compatible without any restrictions (no use of `Reflection` or `dynamic`)
- Simple but powerful tagging system that keeps a clear division between layout and logic
- Compile-time safety with source-generated Data Transfer Objects (DTOs) that automatically adjust to your template text
- Define templates directly in your code with text or import them from template files
- Powerful transformation pipeline that allows using Formatters to modify how values are converted to text and Filters to modify text before insertion into the template
- Hot reload for file-based templates in debug mode
- Thorough AI-friendly documentation*


Lissic is available on [NuGet](https://www.nuget.org/packages/Lissic) and requires .NET 8.0 or newer.
```bash
dotnet add package Lissic
```

For instructions on using Lissic, please see [the documentation](https://github.com/gendeg/Lissic/tree/main/docs).  If you are new to using Lissic, start with the [Getting Started guide](https://github.com/gendeg/Lissic/blob/main/docs/GettingStarted.md).

<sub>**Verified with a simple task management ASP.NET app created by QWEN3.8-27B using only the Lissic documentation as a reference*</sub>

### Simple to Use

Just define your templates and let Lissic prepare the rest:

```csharp
[TemplateText("Hello {{ name | upper }}!")]
public partial class LissicExample {}

// Automatically transforms the partial class into a DTO, with a property for each tag
LissicExample myTemplate = new() { name = "John" };

// LissicProcessor retrieved from Dependency Injection (see Getting Started)
lissicProcessor.RenderToBuffer(myTemplate, HttpResponse.BodyWriter);

// Writes "Hello JOHN!" to the HTTP response body
```

<sup>*Usage Note: `LissicProcessor` should be used as scoped or transient; they are cheap to create and dispose of, but are not thread safe*</sup>

### Benchmarks

##### Small Benchmark

The benchmarks below use Fluid's standard benchmarking job, which creates an HTML list with 100 formatted rows.

| Method                     | Mean         | Allocated  |
|----------------------------|-------------:|-----------:|
| **Lissic_RenderToString**  | **6.582 us** |    18344 B |
| **Lissic_RenderToBuffer**  | **5.782 us** |    **0 B** |
| DotLiquid_Render           |   186.011 us |   717504 B |
| Fluid_Render               |    16.559 us |    40584 B |
| Handlebars_Render          |    26.178 us |   123504 B |
| RazorSlices_RenderToBuffer |    11.320 us |    10592 B |
| Scriban_Render             |    73.207 us |   154776 B |

##### Large Benchmark

Renders a "Catalog" page with 96 products in 8 categories.  Each product has 4 tags, 3 variants in a table, and 3 reviews.  The benchmark features nested loops, boolean decisions, and several common filters.

| Method                     | Mean         | Allocated  |
|----------------------------|-------------:|-----------:|
| Lissic_RenderToString      |   145.752 us |   368720 B |
| **Lissic_RenderToBuffer**  | **77.461 us**|    **0 B** |
| DotLiquid_Render           | 2,944.855 us | 10099824 B |
| Fluid_Render               |   369.721 us |   875736 B |
| Handlebars_Render          |   583.000 us |  1355712 B |
| RazorSlices_RenderToBuffer |   191.940 us |   199176 B |
| Scriban_Render             | 1,290.386 us |  1776784 B |

<sup>*All benchmarks were captured with BenchmarkDotNet using .NET 10 on Windows 11, on a 9800X3D with 32GB of RAM, using the latest versions of each library (as of 5 Dec 2026)*</sup>

---

### Acknowledgements

Huge thank you to Andrew Lock and his [Creating a Source Generator](https://andrewlock.net/series/creating-a-source-generator/) series!

Benchmarks derived from the suite created by Sébastien Ros and [Fluid](https://github.com/sebastienros/fluid).

