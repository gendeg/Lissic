#### Version 0.4.0 (2026-Dec-05)

- Major performance improvements (using new "small benchmark", see below)
  - Large Benchmark to Buffer: 156 us -> 77 us
  - Large Benchmark to String: 221 us -> 146 us
  - Small Benchmark to Buffer: 9.6 us -> 5.8 us
  - Small Benchmark to String: 10.5 us -> 6.6 us
- BREAKING: Updated public API
  - Added to public API:
    - `TemplateParsingException`
  - No longer public:
    - `LissicConfig` class
    - `VariableValue.CreateKindMismatch()`
    - `FilterRegistry.TryCreate()`
    - `HtmlSafeSearch` class
    - `UnknownTagDebug` class
  - Removed (no longer needed):
    - `ITemplateValue`
    - `HtmlSafeSearch.Escapes`
  - Still public, but hidden by editors/IDEs:
    - `LissicTemplate.Template_Index`
    - `LissicTemplate.Get_BranchKey()`
    - `LissicTemplate.Get_Part()`
    - `LissicTemplate.Get_VariableString()`
    - `LissicTemplate.Get_VariableUtf8()`
    - `LissicTemplate.Get_Loop()`
    - `LissicTemplate.Stream_Variable()`
  - `PooledByteWriter` changes:
    - `Length` is now a property with private set (was a public field)
    - `Advance()` now throws when receiving an invalid count
    - `Dispose()` now prevents returning an array to the pool multiple times (like the rest of `PooledByteWriter`, this is not thread safe)
    - Attempting to write to a disposed `PooledByteWriter` will throw `ObjectDisposedException`
  - `Get_VariableUtf8` is now a reserved tag name
  - `Has_Value` and `Inherited_Values` are no longer reserved names
- BREAKING: `Half`, `Int128` and `UInt128` values are now written with invariant culture
- Fixed tags names "name", "writer", "keyName" or "variableName" not compiling
- `OutputSizeThreshold` = 0 now means no limit, as documented
- Very large `repeat` filters now throw instead of overflowing
- Fixed templates in global namespace not compiling
- LissicGen dependency version requirements updated to minimum supported by .NET 8
- Small benchmark changed to alternate between whole numbers and numbers with decimals
  - This disproportionately hurts Lissic relative to its contemporaries because one of the optimizations specifically targets whole numbers, but it provides a more representative benchmark


#### Version 0.3.1 (2026-Dec-02)

- Fix `UnknownBranchKeyDebugMode` and `UnknownTagDebugMode` options not working, even in debug builds
- Fix bug where compound visibility (e.g. "protected internal") would not compile
- `VariableValue`'s `ThrowKindMismatch` renamed to `CreateKindMismatch`
- Fix several minor documentation errors
- Add Native AOT build test project to CI


#### Version 0.3.0 (2026-Nov-24)

- BREAKING: Old deprecated syntax is removed
- Branches can now use other branches as direct actions (e.g. `{{ branch.name [key => branch.subBranch [subKey => output] ] }}`).  Previously, this was only possible through string literals.
- Filter names must now be valid C# identifiers (no verbatim identifiers, i.e. starting with `@`)
- New diagnostic, `LISSIC010`, will trigger for invalid filter names, including empty or null names
- `LISSIC009` (Deprecated Syntax) is no longer used, but will be kept for future use
- Parser has been completely rewritten, the following now appropriately throw TemplateParsingException:
  - `|` with no filter following it (e.g. `{{ var | }}`)
  - Whitespace is not allowed before `?` in optional tags
  - Malformed branch options are now errors instead of being silently dropped
  - Invalid tag names (i.e. invalid C# identifiers) now throw
  - Unknown filters with invalid names are now an error
- New parser improves parsing speed and reduces allocations
- FilterRegistry.Register now throws ArgumentException for empty or invalid names
- Number arguments for filters now use invariant culture
- Tag names, including the command type and whitespace, must be less than 65,536 characters
- Known Issue: "@name" and "name" tags collide, if both are used in the same template


#### Version 0.2.0 (2026-Nov-17)

- BREAKING: Multiple changes to Lissic syntax, old syntax is deprecated and will be removed in 0.3.0
  - Branches now use `,` delimiter (instead of `;`)
  - Branches can now use `_` to add default options (will use prior behavior (i.e. silent skip in Release builds and follow options in Debug builds) when no default is present)
  - Duplicate branch keys are not allowed
  - Use `"` or `'` to identify branch literal strings (rather than `@` and `;`); `""` or `''` are the new escape sequences, respectively
  - Filters drop the no-space-before-parentheses rule
  - String arguments require quotes (`"` or `'`) with `""` or `''` as escape sequences, respectively
  - Filters are no longer enclosed in `<>`, just use `|` before the first filter
  - Tags can be surrounded by optional parentheses, including inside branch options
- Documentation reflects new syntax
- Added `LISSIC009` diagnostic to note old syntax usage


#### Version 0.1.5 (2026-Nov-04)

- Change `LISSIC008` (Empty Template File) severity from Warning to Info
- The GitHub repository now has a Benchmark project that shows the performance comparison code; this does not affect the library itself


#### Version 0.1.4 (2026-Oct-28)

- Add `htmlTextSafe` and `htmlAttrSafe` built-in filters
- Add guards on `remove` and `replace` filters to prevent potential infinite loops
- Add guard on `repeat` filter to mitigate oversized outputs
- Change `Microsoft.Extensions.DependencyInjection` requirement to version 8.0.0, to match library's support for .NET 8


#### Version 0.1.3 (2026-Oct-27)

- Fix bytes written tracking (for max output size) when applying filters
- Change custom filter interface to require returning bytes written; breaking changes like won't be included in patch version changes after Lissic has been shared with the community and won't be included in minor version changes after reaching 1.0.0


#### Version 0.1.2 (2026-Oct-25)

- Add documentation comments to template classes that list all generated properties
- Add support for assigning `byte[]` values to `VariableValue`; will be interpreted as a UTF-8 string
- Fix an issue where part and loop tags inside branch tags will corrupt subsequent branch keys
- Remove use of double underscores in generated class members
- `LISSIC008` diagnostic (empty file) will no longer trigger at the same time as `LISSIC007` (missing file)


#### Version 0.1.1 (2026-Oct-23)

- Fix `IServiceCollection` extensions in .NET 8 and make sure they are awaitable in all versions
- Update `PackageTests` to automatically build and import the latest code


#### Version 0.1.0 (2026-Oct-22)

- Initial Release Features
  - LissicProcessor
  - TemplateCache
  - Source Generation
  - Formatters and Filters