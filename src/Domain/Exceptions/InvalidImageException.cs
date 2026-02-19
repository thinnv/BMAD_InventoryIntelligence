namespace InventoryIntelligence.Domain.Exceptions;

public class InvalidImageException : Exception
{
    public InvalidImageException(string reason)
        : base($"Invalid image: {reason}")
    {
        Reason = reason;
    }

    public InvalidImageException(string reason, Exception innerException)
        : base($"Invalid image: {reason}", innerException)
    {
        Reason = reason;
    }

    public string Reason { get; }
}
