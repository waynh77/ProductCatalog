using MediatR;
using ProductCatalog.Application.Features.Products.DTOs;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync(cancellationToken);

        return products.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.Stock,
            p.CreatedAtUtc,
            p.UpdatedAtUtc)).ToList();
    }
}