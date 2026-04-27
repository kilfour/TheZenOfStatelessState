namespace TheZenOfStatelessState.B_FixingIt;

public static class Generators
{
    public static Func<Random, Result<int>> GenerateInt() =>
        a => new Result<int>(a, a.Next(0, 100));

    public static Func<Random, Result<double>> GenerateDouble() =>
        a => new Result<double>(a, a.NextDouble());

    public static Func<Random, Result<TTwo>> Then<TFirst, TTwo>(
        this Func<Random, Result<TFirst>> first,
        Func<TFirst, Func<Random, Result<TTwo>>> second)
            => a => second(first(a).Value)(a);

    public static Func<Random, Result<TTwo>> Return<TFirst, TTwo>(
        this Func<Random, Result<TFirst>> first,
        Func<TFirst, TTwo> selector) =>
             a => new Result<TTwo>(a, selector(first(a).Value));
}