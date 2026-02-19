using System.Diagnostics;
using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.Common.Security;
using InventoryIntelligence.Domain.Entities;
using InventoryIntelligence.Domain.Enums;
using InventoryIntelligence.Domain.Events;
using InventoryIntelligence.Domain.Exceptions;
using InventoryIntelligence.Domain.ValueObjects;

namespace InventoryIntelligence.Application.Detections.Commands.RunDetection;

[Authorize]
public record RunDetectionCommand : IRequest<RunDetectionResultDto>
{
    public int CatalogId { get; init; }
    public required byte[] ImageData { get; init; }
    public float ConfidenceThreshold { get; init; } = 0.5f;
}

public class RunDetectionCommandHandler : IRequestHandler<RunDetectionCommand, RunDetectionResultDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IObjectDetectionService _detectionService;

    public RunDetectionCommandHandler(
        IApplicationDbContext context,
        IObjectDetectionService detectionService)
    {
        _context = context;
        _detectionService = detectionService;
    }

    public async ValueTask<RunDetectionResultDto> Handle(RunDetectionCommand request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        // Validate catalog exists
        var catalog = await _context.Catalogs
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == request.CatalogId, cancellationToken);

        if (catalog is null)
        {
            throw new CatalogNotFoundException(request.CatalogId);
        }

        // Create detection request record
        var detectionRequest = new DetectionRequest
        {
            CatalogId = request.CatalogId,
            Status = DetectionStatus.Processing,
            ModelVersion = ModelVersion.From(_detectionService.ModelVersion)
        };

        _context.DetectionRequests.Add(detectionRequest);
        await _context.SaveChangesAsync(cancellationToken);

        try
        {
            // Run inference
            var detections = await _detectionService.DetectAsync(
                request.ImageData,
                request.ConfidenceThreshold,
                cancellationToken);

            // Build product lookup by category/label
            var productsByLabel = catalog.Products
                .Where(p => !string.IsNullOrEmpty(p.Category))
                .GroupBy(p => p.Category!.ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.First());

            // Create detection results
            var detectionItems = new List<DetectionItemDto>();

            foreach (var detection in detections)
            {
                var matchedProduct = productsByLabel.GetValueOrDefault(detection.Label.ToLowerInvariant());

                var result = new DetectionResult
                {
                    DetectionRequestId = detectionRequest.Id,
                    DetectedLabel = detection.Label,
                    Confidence = Confidence.From(detection.Confidence),
                    BoundingBox = BoundingBox.Create(detection.X, detection.Y, detection.Width, detection.Height),
                    ProductId = matchedProduct?.Id
                };

                _context.DetectionResults.Add(result);

                detectionItems.Add(new DetectionItemDto
                {
                    Label = detection.Label,
                    Confidence = detection.Confidence,
                    BoundingBox = new BoundingBoxDto
                    {
                        X = detection.X,
                        Y = detection.Y,
                        Width = detection.Width,
                        Height = detection.Height
                    },
                    MatchedProduct = matchedProduct is not null
                        ? new MatchedProductDto
                        {
                            Id = matchedProduct.Id,
                            Sku = matchedProduct.Sku,
                            Name = matchedProduct.Name
                        }
                        : null
                });
            }

            // Update request status
            detectionRequest.Status = DetectionStatus.Completed;
            detectionRequest.AddDomainEvent(new DetectionCompletedEvent(detectionRequest));

            await _context.SaveChangesAsync(cancellationToken);
            stopwatch.Stop();

            return new RunDetectionResultDto
            {
                DetectionRequestId = detectionRequest.Id,
                ModelVersion = _detectionService.ModelVersion,
                TotalDetections = detectionItems.Count,
                Detections = detectionItems,
                ProcessingTime = stopwatch.Elapsed
            };
        }
        catch (Exception ex) when (ex is InvalidImageException or InferenceFailedException)
        {
            detectionRequest.Status = DetectionStatus.Failed;
            detectionRequest.ErrorMessage = ex.Message;
            await _context.SaveChangesAsync(cancellationToken);
            throw;
        }
    }
}
