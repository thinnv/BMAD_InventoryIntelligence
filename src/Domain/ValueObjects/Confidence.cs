namespace InventoryIntelligence.Domain.ValueObjects;

public class Confidence : ValueObject
{
    public float Value { get; private set; }

    private Confidence(float value)
    {
        Value = value;
    }

    public static Confidence From(float value)
    {
        if (value < 0.0f || value > 1.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Confidence must be between 0.0 and 1.0");
        }

        return new Confidence(value);
    }

    public static implicit operator float(Confidence confidence) => confidence.Value;

    public static explicit operator Confidence(float value) => From(value);

    public override string ToString() => Value.ToString("F4");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
