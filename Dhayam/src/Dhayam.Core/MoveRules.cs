namespace Dhayam.Core;

public static class MoveRules
{
    public const int Home = -1;
    /// Route index of the centre, matching the board in game.html.
    public const int Finish = 67;

    /// New position, or null when the value cannot be used on this coin.
    public static int? Move(int position, int value)
    {
        if (position == Finish) return null;
        if (position == Home) return value == 1 ? 0 : null;
        var target = position + value;
        return target <= Finish ? target : null;
    }
}
