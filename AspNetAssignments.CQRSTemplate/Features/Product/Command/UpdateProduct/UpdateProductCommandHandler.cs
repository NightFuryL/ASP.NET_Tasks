using AspNetAssignments.CQRSTemplate.Data;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.Product.Command.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly AppDbContext _dbContext;

    public UpdateProductCommandHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products.FindAsync([request.Id], cancellationToken);
        if (product == null)
        {
            return false;
        }

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Quantity = request.Quantity;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
