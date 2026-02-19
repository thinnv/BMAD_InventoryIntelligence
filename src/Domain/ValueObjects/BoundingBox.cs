namespace InventoryIntelligence.Domain.ValueObjects;

public class BoundingBox : ValueObject
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Width { get; private set; }
    public float Height { get; private set; }

    private BoundingBox(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public static BoundingBox Create(float x, float y, float width, float height)
    {
        if (width < 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width cannot be negative");
        if (height < 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height cannot be negative");

        return new BoundingBox(x, y, width, height);
    }

    public float Area => Width * Height;

    public float CenterX => X + Width / 2;

    public float CenterY => Y + Height / 2;

    public override string ToString() => $"[{X:F2}, {Y:F2}, {Width:F2}, {Height:F2}]";

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return X;
        yield return Y;
        yield return Width;
        yield return Height;
    }
}
