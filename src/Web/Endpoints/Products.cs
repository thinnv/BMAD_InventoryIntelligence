using InventoryIntelligence.Application.Common.Models;
using InventoryIntelligence.Application.Products.Commands.CreateProduct;
using InventoryIntelligence.Application.Products.Commands.DeleteProduct;
using InventoryIntelligence.Application.Products.Commands.UpdateProduct;
using InventoryIntelligence.Application.Products.Queries.GetProducts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace InventoryIntelligence.Web.Endpoints;

public class Products : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetProducts).RequireAuthorization();
        groupBuilder.MapPost(CreateProduct).RequireAuthorization();
        groupBuilder.MapPut(UpdateProduct, "{id}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteProduct, "{id}").RequireAuthorization();
    }

    public async Task<Ok<PaginatedList<ProductDto>>> GetProducts(
        ISender sender,
        int? catalogId = null,
        string? category = null,
        string? search = null,
        int pageNumber = 1,
        int pageSize = 20)
    {
        var products = await sender.Send(new GetProductsQuery
        {
            CatalogId = catalogId,
            Category = category,
            SearchTerm = search,
            PageNumber = pageNumber,
            PageSize = pageSize
        });

        return TypedResults.Ok(products);
    }

    public async Task<Results<Created<int>, NotFound>> CreateProduct(ISender sender, CreateProductCommand command)
    {
        try
        {
            var id = await sender.Send(command);
            return TypedResults.Created($"/{nameof(Products)}/{id}", id);
        }
        catch (Domain.Exceptions.CatalogNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    public async Task<Results<NoContent, BadRequest, NotFound>> UpdateProduct(ISender sender, int id, UpdateProductCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        try
        {
            await sender.Send(command);
            return TypedResults.NoContent();
        }
        catch (Ardalis.GuardClauses.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    public async Task<Results<NoContent, NotFound>> DeleteProduct(ISender sender, int id)
    {
        try
        {
            await sender.Send(new DeleteProductCommand(id));
            return TypedResults.NoContent();
        }
        catch (Ardalis.GuardClauses.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
}
