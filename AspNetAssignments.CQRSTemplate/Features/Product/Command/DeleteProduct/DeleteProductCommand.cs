using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Command.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;
