using TheZenOfStatelessState.B_FixingIt;

namespace TheZenOfStatelessState.C_LinqingItAllUp;

public static class GeneratorsToLinq
{
    public static Func<Random, Result<TValueTwo>> Select<TValueOne, TValueTwo>(
        this Func<Random, Result<TValueOne>> first,
        Func<TValueOne, TValueTwo> selector) =>
             a => new Result<TValueTwo>(a, selector(first(a).Value));

    public static Func<Random, Result<TValueTwo>> SelectMany<TValueOne, TValueTwo>(
        this Func<Random, Result<TValueOne>> first,
        Func<TValueOne, Func<Random, Result<TValueTwo>>> second)
            => a => second(first(a).Value)(a);

    public static Func<Random, Result<TValueThree>> SelectMany<TValueOne, TValueTwo, TValueThree>(
            this Func<Random, Result<TValueOne>> generator,
            Func<TValueOne, Func<Random, Result<TValueTwo>>> selector,
            Func<TValueOne, TValueTwo, TValueThree> projector)
        => generator.SelectMany(x => selector(x).Select(y => projector(x, y)));
}