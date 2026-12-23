namespace Dhayam.Core;

public static class Dice
{
    /// Faces are 0 (empty), 1, 2 or 3. Two empty faces count as 12.
    public static int Value(int a, int b) => a + b == 0 ? 12 : a + b;
    public static bool GivesExtraTurn(int value) => value is 1 or 5 or 6 or 12;
    public static int Throw(Random r) => Value(r.Next(4), r.Next(4));
}
