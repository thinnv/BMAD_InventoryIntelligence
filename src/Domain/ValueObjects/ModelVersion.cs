namespace InventoryIntelligence.Domain.ValueObjects;

public class ModelVersion : ValueObject
{
    public string Value { get; private set; }

    private ModelVersion(string value)
    {
        Value = value;
    }

    public static ModelVersion From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Model version cannot be empty", nameof(value));
        }

        return new ModelVersion(value);
    }

    public static implicit operator string(ModelVersion version) => version.Value;

    public static explicit operator ModelVersion(string value) => From(value);

    public override string ToString() => Value;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
