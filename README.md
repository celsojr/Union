# Union Demo — Technical Notes

This repo is a small, focused demo of **C# union types** (preview feature) and a compact pattern for partitioning data into typed buckets. It is meant to be read by engineers who want to see how unions behave in real code, what compiler settings are required, and how to work with union cases at runtime.

## What This Project Shows

1. **C# union types in action (preview)**  
   Unions are declared with the `union` keyword (e.g., `public union ParseResult(Valid, Invalid);`).  
   The demo uses that union to represent a parsed value that is either `Valid` (int) or `Invalid` (string).

2. **Pattern matching over union cases**  
   Because union cases don’t form a classic inheritance chain, you must pattern-match explicitly.  
   LINQ helpers like `OfType<T>()` do **not** work for union cases.

3. **Small ergonomic helpers**  
   `PrettyList<T>` provides readable list output for the demo, and `PartitionWith` is an extension method that splits input into typed buckets based on a classifier.

## Project Layout

- `Program.cs`  
  Entry point. Defines the union and runs the partitioning demo.

- `Extensions.cs`  
  `PartitionWith(...)` extension for `IEnumerable<string>` that classifies each item into a union case and accumulates results.

- `PrettyList.cs`  
  Tiny `List<T>` wrapper that prints either `[1; 2; 3]` or `["a"; "b"]`.

- `UnionAttribute.cs`  
  Declares `UnionAttribute` and `IUnion` in `System.Runtime.CompilerServices`.  
  These are **compiler-facing stubs** used by the preview union feature.

## Build & Run (Preview Compiler Required)

This repository uses **preview** language features:

- `LangVersion` must be `preview` (already set in `Union.csproj`).
- A compatible **preview compiler** is required.

Minimal compile config in `Union.csproj`:

```xml
<PropertyGroup>
  <LangVersion>preview</LangVersion>
</PropertyGroup>
```

## Key Code Notes

1. **Union declaration (preview syntax)**  
   `ParseResult` is a union of `Valid` and `Invalid`:
   - `Valid` is a record wrapping `int`
   - `Invalid` is a record wrapping `string`

2. **Why explicit pattern matching is used**  
   In `Extensions.cs`, union cases are handled via `switch`:
   ```csharp
   switch (r)
   {
       case Valid n:
           acc.numbers.Add(n.Value);
           break;
       case Invalid s:
           acc.strings.Add(s.Value);
           break;
   }
   ```
   This is necessary because union cases are **not** treated as a typical class hierarchy.  
   Union cases are not discoverable via `OfType<T>()`.

3. **Partitioning logic**  
   `PartitionWith` takes an input sequence and a classifier (`Func<string, ParseResult>`), then:
   - transforms each item into a `ParseResult`
   - aggregates results into two lists

4. **Output formatting**  
   `PrettyList<T>.ToString()`:
   - prints integers without quotes
   - prints strings with quotes

## Expected Output (Program.cs)

Given input:
```
["42", "hello", "7", "oops", "99"]
```

`Main()` prints:
```
[42; 7; 99]
["hello"; "oops"]
```

## Gotchas & Constraints

1. **Preview-only**  
   The `union` keyword is not part of stable C#. You must compile with preview tools. Squiggles are expected.

2. **No inheritance for cases**  
   Union cases do not behave like base-class polymorphism, so:
   - no `OfType<T>()`
   - prefer explicit `switch` / pattern matching

3. **`UnionAttribute` / `IUnion` are compiler hooks**  
   The attribute and interface exist to satisfy the compiler’s expectations for unions.  
   The `Value` property is a *runtime convenience* only; pattern matching still relies on the declared cases.

## Extending the Demo

If you want to add new cases:

1. Add the new record type (e.g., `record Warning(string Message);`)
2. Add it to the union declaration
3. Update the `switch` in `PartitionWith(...)` to handle it

## References for Engineers

- Preview feature: **C# union types**  
  Use with caution in production; compiler and syntax may change.
- Pattern matching is the canonical way to consume union cases.

