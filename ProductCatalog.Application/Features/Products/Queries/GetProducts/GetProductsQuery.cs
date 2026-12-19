using MediatR;
using ProductCatalog.Application.Features.Products.DTOs;

namespace ProductCatalog.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery : IRequest<IReadOnlyList<ProductDto>>;