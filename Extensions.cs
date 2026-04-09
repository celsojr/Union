namespace Union
{
    static class Extensions
    {
        public static (PrettyList<int> numbers, PrettyList<string> strings) PartitionWith(
            this IEnumerable<string> input,
            Func<string, ParseResult> classifier)
        {
            return input.Select(classifier).Aggregate(
                (numbers: new PrettyList<int>(), strings: new PrettyList<string>()),
                (acc, r) =>
                {
                    // Pattern matching is required here because union types do not form a traditional
                    // inheritance hierarchy. As a result, LINQ operators like `OfType<T>()` cannot
                    // be used to filter specific union cases.
                    //
                    // Instead, we use a switch statement to match and extract each case explicitly.
                    switch (r)
                    {
                        case Valid n:
                            acc.numbers.Add(n.Value);
                            break;
                        case Invalid s:
                            acc.strings.Add(s.Value);
                            break;
                    }
                    return acc;
                }
            );
        }
    }
}
