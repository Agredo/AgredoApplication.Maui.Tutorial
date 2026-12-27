namespace AgredoApplication.Tutorial;

/// <summary>A rectangle in device-independent units.</summary>
public readonly record struct Area(double X, double Y, double Width, double Height)
{
    public double Right => X + Width;

    public double Bottom => Y + Height;

    public bool IsEmpty => Width <= 0 || Height <= 0;
}

/// <summary>
/// Where the parts of a highlight go. The dimmed surface consists of four pieces around the element,
/// so the element itself stays free: it can be seen, used and found by a screen reader.
/// </summary>
/// <param name="Hole">The free area, or null when there is nothing to highlight.</param>
/// <param name="Shades">The dimmed pieces: above, left, right and below, or a single one.</param>
/// <param name="Bubble">Position and width of the bubble. The height is the one that was passed in.</param>
/// <param name="IsBelow">True when the bubble is below the element.</param>
public sealed record Spotlight(Area? Hole, IReadOnlyList<Area> Shades, Area Bubble, bool IsBelow)
{
    /// <param name="width">Width of the page.</param>
    /// <param name="height">Height of the page.</param>
    /// <param name="target">The element, or null.</param>
    /// <param name="bubbleHeight">Measured height of the bubble.</param>
    /// <param name="maximumBubbleWidth">Keeps the bubble readable on wide screens.</param>
    /// <param name="padding">Air around the element.</param>
    /// <param name="margin">Distance to the edges and between element and bubble.</param>
    public static Spotlight Compute(double width, double height, Area? target, double bubbleHeight, Placement placement, double maximumBubbleWidth = 420, double padding = 6, double margin = 12)
    {
        var bubbleWidth = Math.Min(maximumBubbleWidth, Math.Max(0, width - (2 * margin)));
        if (target is not { } element || Free(element, width, height, padding) is not { IsEmpty: false } hole)
        {
            return new Spotlight(null, [new Area(0, 0, width, height)], new Area((width - bubbleWidth) / 2, Math.Max(margin, (height - bubbleHeight) / 2), bubbleWidth, bubbleHeight), false);
        }

        var roomAbove = hole.Y;
        var roomBelow = height - hole.Bottom;
        var needed = bubbleHeight + (2 * margin);
        var isBelow = placement switch
        {
            Placement.Above => roomAbove < needed && roomBelow > roomAbove,
            Placement.Below => roomBelow >= needed || roomBelow >= roomAbove,
            _ => roomBelow >= roomAbove,
        };
        var y = isBelow ? hole.Bottom + margin : hole.Y - margin - bubbleHeight;
        y = Math.Clamp(y, margin, Math.Max(margin, height - bubbleHeight - margin));
        var x = Math.Clamp(hole.X + (hole.Width / 2) - (bubbleWidth / 2), margin, Math.Max(margin, width - bubbleWidth - margin));

        return new Spotlight(
            hole,
            [
                new Area(0, 0, width, hole.Y),
                new Area(0, hole.Y, hole.X, hole.Height),
                new Area(hole.Right, hole.Y, width - hole.Right, hole.Height),
                new Area(0, hole.Bottom, width, height - hole.Bottom),
            ],
            new Area(x, y, bubbleWidth, bubbleHeight),
            isBelow);
    }

    private static Area Free(Area element, double width, double height, double padding)
    {
        var left = Math.Clamp(element.X - padding, 0, width);
        var top = Math.Clamp(element.Y - padding, 0, height);
        return new Area(left, top, Math.Clamp(element.Right + padding, 0, width) - left, Math.Clamp(element.Bottom + padding, 0, height) - top);
    }
}
