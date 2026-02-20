using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Application.Detections.Commands.RunDetection;
using InventoryIntelligence.Application.Detections.Queries.GetDetectionHistory;
using InventoryIntelligence.Domain.Enums;
using InventoryIntelligence.Domain.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace InventoryIntelligence.Web.Endpoints;

public class RunDetectionRequest
{
    public int CatalogId { get; set; }
    public float? ConfidenceThreshold { get; set; }
    public IFormFile? Image { get; set; }
}

public class Detections : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(RunDetection, "analyze").RequireAuthorization().DisableAntiforgery();
        groupBuilder.MapGet(GetDetectionHistory, "history").RequireAuthorization();
    }

    public async Task<Results<Ok<RunDetectionResultDto>, NotFound, BadRequest<string>>> RunDetection(
        ISender sender,
        [FromForm] RunDetectionRequest request)
    {
        if (request.Image is null || request.Image.Length == 0)
        {
            return TypedResults.BadRequest("Image file is required.");
        }

        using var memoryStream = new MemoryStream();
        await request.Image.CopyToAsync(memoryStream);
        var imageData = memoryStream.ToArray();

        try
        {
            var result = await sender.Send(new RunDetectionCommand
            {
                CatalogId = 1,
                ImageData = imageData,
                ConfidenceThreshold = request.ConfidenceThreshold ?? 0.5f
            });

            return TypedResults.Ok(result);
        }
        catch (CatalogNotFoundException)
        {
            return TypedResults.NotFound();
        }
        catch (InvalidImageException ex)
        {
            return TypedResults.BadRequest($"Invalid image: {ex.Message}");
        }
        catch (InferenceFailedException ex)
        {
            return TypedResults.BadRequest($"Detection failed: {ex.Message}");
        }
    }

    public async Task<Ok<PaginatedList<DetectionHistoryDto>>> GetDetectionHistory(
        ISender sender,
        int? catalogId = null,
        DetectionStatus? status = null,
        int pageNumber = 1,
        int pageSize = 20)
    {
        var history = await sender.Send(new GetDetectionHistoryQuery
        {
            CatalogId = catalogId,
            Status = status,
            PageNumber = pageNumber,
            PageSize = pageSize
        });

        return TypedResults.Ok(history);
    }
}
