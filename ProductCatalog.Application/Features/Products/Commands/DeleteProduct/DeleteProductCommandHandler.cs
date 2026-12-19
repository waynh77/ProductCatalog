using MediatR;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(IProductRepository repository)
    : IRequestHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return false;

        repository.Delete(product);
        await repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}