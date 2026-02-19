using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Application.Detections.Commands.RunDetection;
using InventoryIntelligence.Application.Detections.Queries.GetDetectionHistory;
using InventoryIntelligence.Domain.Enums;
using InventoryIntelligence.Domain.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace InventoryIntelligence.Web.Endpoints;

public class Detections : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(RunDetection, "analyze").RequireAuthorization().DisableAntiforgery();
        groupBuilder.MapGet(GetDetectionHistory, "history").RequireAuthorization();
    }

    public async Task<Results<Ok<RunDetectionResultDto>, NotFound, BadRequest<string>>> RunDetection(
        ISender sender,
        [FromForm] int catalogId,
        [FromForm] float? confidenceThreshold,
        IFormFile image)
    {
        if (image is null || image.Length == 0)
        {
            return TypedResults.BadRequest("Image file is required.");
        }

        using var memoryStream = new MemoryStream();
        await image.CopyToAsync(memoryStream);
        var imageData = memoryStream.ToArray();

        try
        {
            var result = await sender.Send(new RunDetectionCommand
            {
                CatalogId = catalogId,
                ImageData = imageData,
                ConfidenceThreshold = confidenceThreshold ?? 0.5f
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
