using MediatR;
using ProductCatalog.Application.Features.Products.Commands.CreateProduct;
using ProductCatalog.Application.Features.Products.Commands.DeleteProduct;
using ProductCatalog.Application.Features.Products.Commands.UpdateProduct;
using ProductCatalog.Application.Features.Products.Queries.GetProductById;
using ProductCatalog.Application.Features.Products.Queries.GetProducts;

namespace ProductCatalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetProductsQuery(), ct);
            return Results.Ok(result);
        })
        .WithName("GetAllProducts")
        .WithSummary("Mengambil semua data produk");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id), ct);
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductById")
        .WithSummary("Mengambil satu produk berdasarkan ID");

        group.MapPost("/", async (CreateProductCommand command, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(command, ct);
            return Results.Created($"/api/products/{id}", new { Id = id });
        })
        .WithName("CreateProduct")
        .WithSummary("Menambahkan produk baru");

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProductCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            if (id != command.Id)
                return Results.BadRequest(new { Message = "ID di URL dan Body tidak cocok." });

            var updated = await sender.Send(command, ct);
            return updated ? Results.NoContent() : Results.NotFound();
        })
        .WithName("UpdateProduct")
        .WithSummary("Memperbarui data produk");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteProductCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteProduct")
        .WithSummary("Menghapus produk");

        return app;
    }
}