using QuickPulse;
using QuickPulse.Show;
using QuickPulse.Arteries;
using TheZenOfStatelessState.A_PassingTheBuck;
using TheZenOfStatelessState.B_FixingIt;
using TheZenOfStatelessState.C_LinqingItAllUp;

namespace TheZenOfStatelessState;


public class TalkingTheTalk
{
    [Fact]
    public void Generating_an_integer_between_zero_and_a_hundred()
    {
        var random = new Random().Next(0, 100);
        PulseIt("Random Int", random);
    }

    [Fact]
    public void With_a_seed()
    {
        var seed = 42;
        var random = new Random(seed).Next(0, 100); // <= 66
        PulseIt("Seeded", random);
    }

    [Fact]
    public void Two_ints_and_a_double()
    {
        var random = new Random(42);
        var firstNumber = random.Next(0, 100);   // <= 66
        var secondNumber = random.Next(0, 100);  // <= 14
        var theDouble = random.NextDouble();     // <= 0.12551828945312568
        PulseIt("Two Ints and a Double", (firstNumber, secondNumber, theDouble));
    }

    [Fact]
    public void An_int_a_double_and_another_int()
    {
        var random = new Random(42);
        var firstNumber = random.Next(0, 100);   // <= 66
        var theDouble = random.NextDouble();     // <= 0.14090729837348093
        var secondNumber = random.Next(0, 100);  // <= 12
        PulseIt("Int, Double, Int", (firstNumber, theDouble, secondNumber));
    }

    [Fact]
    public void Passing_the_buck()
    {
        var result = Pass.TheBuck(new Random(42)); // <= ( 66, 14, 0.12551828945312568 )
        PulseIt("With Antlers", result);
    }

    [Fact]
    public void Fixing_it()
    {
        var generator =
            Generators.GenerateInt().Then(a =>
            Generators.GenerateInt().Then(b =>
            Generators.GenerateDouble().Then<double, (int, int, double)>(c =>
                r => new Result<(int, int, double)>(r, (a, b, c)))));
        var result = generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
        PulseIt("Fixing It", result);
    }

    [Fact]
    public void More_Sugar()
    {
        var generator =
            Generators.GenerateInt().Then(a =>
            Generators.GenerateInt().Then(b =>
            Generators.GenerateDouble().Return(c => (a, b, c))));
        var result = generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
        PulseIt("More Sugar", result);
    }

    [Fact]
    public void Linqing_it_all_up()
    {
        var generator =
            from a in Generators.GenerateInt()
            from b in Generators.GenerateInt()
            from c in Generators.GenerateDouble()
            select (a, b, c);
        var result = generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
        PulseIt("Linqing it all up", result);
    }

    private static void PulseIt(string caption, object thing)
    {
        var line = new string('-', 80);
        Signal.From<string>(a => Pulse.Trace(a))
            .SetArtery(FileLog.Append("demo.log"))
            .Pulse($"-- {caption}")
            .Pulse($"{Introduce.This(thing, false)}")
            .Pulse($"{line}");
    }
}
