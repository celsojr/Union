static ParseResult Parse(string s)
    => int.TryParse(s, out int n)
        ? new Valid(n)
        : new Invalid(s);

string[] input = ["42", "hello", "7", "oops", "99"];
var (parsed, errors) = input.PartitionWith(Parse);

WriteLine("parsed = " + parsed);
WriteLine("errors = " + errors);

// parsed = [42; 7; 99]
// errors = ["hello"; "oops"]
