
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public sealed class UnionAttribute : Attribute;

    public interface IUnion
    {
        // Gets the underlying value of the currently active union case as an object.
        //
        // This is a runtime convenience for inspecting or working with the value
        // in a non-generic or loosely-typed manner.
        //
        // Note:
        // - This property is NOT used by the compiler for pattern matching.
        // - Pattern matching and exhaustiveness are determined by the declared union cases.
        // - Accessing the value through `object` loses static type safety and should generally
        //   be avoided in favor of pattern matching.
        object? Value { get; }
    }
}
