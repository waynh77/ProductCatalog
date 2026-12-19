using MediatR;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return false;

        product.Update(request.Name, request.Description, request.Price, request.Stock);
        repository.Update(product);
        await repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}