# The Zen of Stateless State

> An example of how to make hidden mutable state explicit and composable.

This is a small teaching example for C# developers exploring state, composition, pure functions and LINQ query syntax.

It is not intended as production code or as a replacement for `Random`.

## Generating Random Stuff

F.i. an integer:

```csharp
new Random().Next(0, 100);
```

## Reproduce It

What if we have some kind of random generation, and for some reason, we want to do it again, but we would like to result in the same outcome.

See world/map generation in a game for example.

We use a `Seed`:

```csharp
var seed = 42;
var random = new Random(seed).Next(0, 100); // <= 66
```

## Reproduce a Sequence

If we want to do this while generating more than one thing, we need to reuse the seeded random generator.

```csharp
var random = new Random(42);
var firstNumber = random.Next(0, 100);   // <= 66
var secondNumber = random.Next(0, 100);  // <= 14
var theDouble = random.NextDouble();     // <= 0.12551828945312568
```

This is our stateful system. Each `.Next()` changes the state of the `Random` object. In order for our result to be reproducible we need to make sure that everything happens in the same order.

For instance, if we do:

```csharp
var random = new Random(42);
var firstNumber = random.Next(0, 100);   // <= 66
var theDouble = random.NextDouble();     // <= 0.14090729837348093
var secondNumber = random.Next(0, 100);  // <= 12
```

You can see we get a different result, so it should be clear the `Random` generator needs to be as hidden (a.k.a private) as possible.

## Passing the Buck

Probably the easiest sure-fire way to achieve this goal, is to create the seeded generator at the start of generation and just pass it around from one function to another along with any other arguments.

This in order to avoid sneaky calls to `MySingleton.RandomGenerator` for instance.

```csharp
Pass.TheBuck(new Random(42)); // <= ( 66, 14, 0.12551828945312568 )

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
```

Although easy might not be the right word to use here. As you can see, we do get the expected result back, but the chaining can get hairy quickly, even if there is definitely some more sugar that could be used. A collector class for instance.

What is more of a concern is that `Random` is, even though better protected, still in plain sight, ready to be taken for a ride by an unaware team mate of ours.

### Can We Fix It?

Yes, we can!

Well we can't do away with the state entirely, it is a stateful system after all. But by chaining the function calls, effectively turning a statement block into an expression, we already made it really hard to mess up the ordering of things.

So let's try to clean it up, arguably by making it uglier first.

We can create a class that carries the state and values around for us, like so:

```csharp
public class Result<T>
{
    public Random Random { get; }
    public T Value { get; }

    public Result(Random random, T value)
    {
        Random = random;
        Value = value;
    }
}
```

If we then define the `GenerateSomething(...)` functions as higher-order functions, we can reuse them and compose them later.

```csharp
public static class Generators
{
    public static Func<Random, Result<int>> GenerateInt() =>
        a => new Result<int>(a, a.Next(0, 100));

    public static Func<Random, Result<double>> GenerateDouble() =>
        a => new Result<double>(a, a.NextDouble());
}
```

So these are functions that return a function. The returned function takes a `Random` and it itself returns a `Result<T>`.

As we've seen above the Result contains both the `Random` object and the generated value.

Now we need a composition function, i.e. given f() and g(), hand me a new function that does f(g()). This is a bit messy in C# and it always takes me a while to get the types right, but for our current example it looks like this:

```csharp
public static Func<Random, Result<TTwo>> Then<TFirst, TTwo>(
    this Func<Random, Result<TFirst>> first,
    Func<TFirst, Func<Random, Result<TTwo>>> second)
        => a => second(first(a).Value)(a);
```

So now we can write:

```csharp
var generator =
    Generators.GenerateInt().Then(a =>
    Generators.GenerateInt().Then(b =>
    Generators.GenerateDouble().Then<double, (int, int, double)>(c =>
        r => new Result<(int, int, double)>(r, (a, b, c)))));

generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
```

Getting somewhere.

Note also that the generator variable here is a function.

### More Sugar

The last then in above example is still looking quite troublesome, so again, let's try to fix that by defining a new helper method.

```csharp
public static Func<Random, Result<TTwo>> Return<TFirst, TTwo>(
    this Func<Random, Result<TFirst>> first,
    Func<TFirst, TTwo> selector) =>
        a => new Result<TTwo>(a, selector(first(a).Value));
```

This is just a refactoring of the example above, which now becomes:

```csharp
var generator =
    Generators.GenerateInt().Then(a =>
    Generators.GenerateInt().Then(b =>
    Generators.GenerateDouble().Return(c => (a, b, c))));

var result = generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
```

Now doesn't that look familiar?

Basically, if we rename `Then(...)` to `SelectMany(...)` and `Return(...)` to `Select(...)` it's a dead ringer for basic LINQ method syntax!

## Linqing It All Up

So let's do just that.

And here's the thing, ..., LINQ query syntax is also just a bit of sugaring, although I think at this point we should call it honey.

In essence if you provide the correct overloads, query syntax works for your own classes.

This is how other LINQ providers hook into the language.

So by doing:

```csharp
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
}
```

And to be fair, you need a third overload in order to satisfy the compiler, but let's not get into that ;-).

We can now write:

```csharp
var generator =
    from a in Generators.GenerateInt()
    from b in Generators.GenerateInt()
    from c in Generators.GenerateDouble()
    select (a, b, c);

var result = generator(new Random(42)).Value; // <= ( 66, 14, 0.12551828945312568 )
```

A.k.a: The Zen of Stateless State

As an aside: By using the C# `delegate` keyword a lot of the type soup in above examples can be simplified.

## Did We Actually Remove State?

Not entirely.

The `Random` instance is still mutable and calls such as `Next()` still change its internal state.

What we did was make the state dependency explicit and control how it flows through the computation.

That is the main idea here: state does not necessarily have to disappear to become easier to reason about.

It can be made explicit, constrained and composed.
