using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Command.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Quantity
) : IRequest<Guid>;
