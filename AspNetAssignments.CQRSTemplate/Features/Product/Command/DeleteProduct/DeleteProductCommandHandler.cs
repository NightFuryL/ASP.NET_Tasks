using AspNetAssignments.CQRSTemplate.Data;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Command.DeleteProduct;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly AppDbContext _appDbContext;

    public DeleteProductCommandHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _appDbContext.Products.FindAsync([request.Id], cancellationToken);
        if (product == null)
        {
            return false;
        }

        _appDbContext.Products.Remove(product);
        await _appDbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
