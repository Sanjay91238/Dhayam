using Dhayam.Core;
using NUnit.Framework;

namespace Dhayam.Core.Tests;

public class RulesTests
{
    [TestCase(0, 0, 12)]
    [TestCase(0, 1, 1)]
    [TestCase(3, 3, 6)]
    public void DiceValue(int a, int b, int expected) => Assert.That(Dice.Value(a, b), Is.EqualTo(expected));

    [Test]
    public void OnlyOneOpensACoin()
    {
        Assert.That(MoveRules.Move(MoveRules.Home, 1), Is.EqualTo(0));
        Assert.That(MoveRules.Move(MoveRules.Home, 5), Is.Null);
    }

    [Test]
    public void FinishNeedsExactValue() => Assert.That(MoveRules.Move(MoveRules.Finish - 2, 3), Is.Null);
}
