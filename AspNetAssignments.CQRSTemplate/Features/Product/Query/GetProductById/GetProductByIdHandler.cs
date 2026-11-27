using AspNetAssignments.CQRSTemplate.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Query.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly AppDbContext _appDbContext;

    public GetProductByIdHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _appDbContext.Products.AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Quantity, p.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
