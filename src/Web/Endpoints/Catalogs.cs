using InventoryIntelligence.Application.Catalogs.Commands.CreateCatalog;
using InventoryIntelligence.Application.Catalogs.Commands.DeleteCatalog;
using InventoryIntelligence.Application.Catalogs.Commands.UpdateCatalog;
using InventoryIntelligence.Application.Catalogs.Queries.GetCatalogById;
using InventoryIntelligence.Application.Catalogs.Queries.GetCatalogs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace InventoryIntelligence.Web.Endpoints;

public class Catalogs : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetCatalogs).RequireAuthorization();
        groupBuilder.MapGet(GetCatalogById, "{id}").RequireAuthorization();
        groupBuilder.MapPost(CreateCatalog).RequireAuthorization();
        groupBuilder.MapPut(UpdateCatalog, "{id}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteCatalog, "{id}").RequireAuthorization();
    }

    public async Task<Ok<IReadOnlyList<CatalogBriefDto>>> GetCatalogs(ISender sender, bool? isActive = null)
    {
        var catalogs = await sender.Send(new GetCatalogsQuery { IsActive = isActive });
        return TypedResults.Ok(catalogs);
    }

    public async Task<Results<Ok<CatalogDto>, NotFound>> GetCatalogById(ISender sender, int id)
    {
        try
        {
            var catalog = await sender.Send(new GetCatalogByIdQuery(id));
            return TypedResults.Ok(catalog);
        }
        catch (Domain.Exceptions.CatalogNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    public async Task<Created<int>> CreateCatalog(ISender sender, CreateCatalogCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/{nameof(Catalogs)}/{id}", id);
    }

    public async Task<Results<NoContent, BadRequest, NotFound>> UpdateCatalog(ISender sender, int id, UpdateCatalogCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        try
        {
            await sender.Send(command);
            return TypedResults.NoContent();
        }
        catch (Domain.Exceptions.CatalogNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    public async Task<Results<NoContent, NotFound>> DeleteCatalog(ISender sender, int id)
    {
        try
        {
            await sender.Send(new DeleteCatalogCommand(id));
            return TypedResults.NoContent();
        }
        catch (Domain.Exceptions.CatalogNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
}
