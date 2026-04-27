namespace TheZenOfStatelessState.B_FixingIt;

public class Result<T>(Random random, T value)
{
    public Random Random { get; } = random;
    public T Value { get; } = value;
}
