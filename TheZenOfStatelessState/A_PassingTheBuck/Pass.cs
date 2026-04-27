namespace TheZenOfStatelessState.A_PassingTheBuck;

public static class Pass
{
    public static (int, int, double) TheBuck(Random random)
        => GenerateFirstInt(random);

    private static (int, int, double) GenerateFirstInt(Random random)
        => GenerateSecondInt(random, random.Next(0, 100));

    private static (int, int, double) GenerateSecondInt(Random random, int firstNumber)
        => GenerateDouble(random, firstNumber, random.Next(0, 100));

    private static (int, int, double) GenerateDouble(Random random, int firstNumber, int secondNumber)
        => (firstNumber, secondNumber, random.NextDouble());
}