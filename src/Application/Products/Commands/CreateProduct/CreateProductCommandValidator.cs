using InventoryIntelligence.Application.Common.Interfaces;

namespace InventoryIntelligence.Application.Products.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.CatalogId)
            .GreaterThan(0);

        RuleFor(v => v.Sku)
            .NotEmpty()
            .MaximumLength(50)
            .MustAsync(BeUniqueSku)
            .WithMessage("SKU already exists in this catalog.");

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(v => v.Category)
            .MaximumLength(100);

        RuleFor(v => v.ImageUrl)
            .MaximumLength(500);
    }

    private async Task<bool> BeUniqueSku(CreateProductCommand command, string sku, CancellationToken cancellationToken)
    {
        return !await _context.Products
            .AnyAsync(p => p.CatalogId == command.CatalogId && p.Sku == sku, cancellationToken);
    }
}
