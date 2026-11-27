using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Query.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
