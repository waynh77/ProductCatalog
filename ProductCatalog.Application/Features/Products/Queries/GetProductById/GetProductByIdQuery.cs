using MediatR;
using ProductCatalog.Application.Features.Products.DTOs;

namespace ProductCatalog.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;