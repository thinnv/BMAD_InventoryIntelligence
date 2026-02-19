namespace InventoryIntelligence.Application.Detections.Commands.RunDetection;

public class RunDetectionCommandValidator : AbstractValidator<RunDetectionCommand>
{
    private const int MaxImageSizeBytes = 10 * 1024 * 1024; // 10 MB

    public RunDetectionCommandValidator()
    {
        RuleFor(v => v.CatalogId)
            .GreaterThan(0)
            .WithMessage("CatalogId must be greater than 0.");

        RuleFor(v => v.ImageData)
            .NotEmpty()
            .WithMessage("Image data is required.")
            .Must(data => data.Length <= MaxImageSizeBytes)
            .WithMessage($"Image size must not exceed {MaxImageSizeBytes / 1024 / 1024} MB.");

        RuleFor(v => v.ConfidenceThreshold)
            .InclusiveBetween(0.0f, 1.0f)
            .WithMessage("Confidence threshold must be between 0.0 and 1.0.");
    }
}
