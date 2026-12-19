using FluentValidation;

namespace ProductCatalog.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama produk wajib diisi.")
            .MaximumLength(150).WithMessage("Nama produk maksimal 150 karakter.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Deskripsi maksimal 500 karakter.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Harga produk harus lebih dari 0.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stok tidak boleh bernilai negatif.");
    }
}