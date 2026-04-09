namespace Union
{
    class PrettyList<T> : List<T>
    {
        private readonly Func<T, string>? _formatter;

        public PrettyList() {}

        public PrettyList(IEnumerable<T> items, Func<T, string>? formatter = null)
            : base(items)
        {
            _formatter = formatter;
        }

        public override string ToString()
        {
            if (_formatter != null)
                return "[" + string.Join("; ", this.Select(_formatter)) + "]";

            return typeof(T) == typeof(int)
                ? "[" + string.Join("; ", this) + "]"
                : "[\"" + string.Join("\"; \"", this.Cast<string>()) + "\"]";
        }
    }
}
