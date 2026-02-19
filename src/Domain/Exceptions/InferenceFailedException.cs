namespace InventoryIntelligence.Domain.Exceptions;

public class InferenceFailedException : Exception
{
    public InferenceFailedException(string reason)
        : base($"Inference failed: {reason}")
    {
        Reason = reason;
    }

    public InferenceFailedException(string reason, Exception innerException)
        : base($"Inference failed: {reason}", innerException)
    {
        Reason = reason;
    }

    public string Reason { get; }
}
