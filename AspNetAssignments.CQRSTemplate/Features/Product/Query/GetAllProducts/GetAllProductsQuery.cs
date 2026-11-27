using AspNetAssignments.CQRSTemplate.Features.Product.Query.GetProductById;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Query.GetAllProducts;

public record GetAllProductsQuery() : IRequest<List<ProductDto>>;
