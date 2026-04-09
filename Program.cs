/**
 * NOTE:
 * This code uses C# union types (`union ParseResult(ParsedInt, ParsedString)`),
 * which are currently a preview feature.
 *
 * To compile:
 * 1. Use a C# 12 or later preview compiler.
 * 2. Add <LangVersion>preview</LangVersion> to your .csproj:
 *
 * <PropertyGroup>
 *     <LangVersion>preview</LangVersion>
 * </PropertyGroup>
 */
namespace Union
{
    using static System.Console;

    public record Valid(int Value);
    public record Invalid(string Value);
    public union ParseResult(Valid, Invalid);

    class Program
    {
        static ParseResult Parse(string s)
            => int.TryParse(s, out int n)
                ? new Valid(n)
                : new Invalid(s);

        static void Main()
        {
            string[] input = ["42", "hello", "7", "oops", "99"];
            var (numbers, strings) = input.PartitionWith(Parse);

            WriteLine(numbers);
            WriteLine(strings);
        }
    }
}
