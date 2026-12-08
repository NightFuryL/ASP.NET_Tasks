using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspNetAssignments.CQRSTemplate.Features.Product.Command.CreateProduct;
using AspNetAssignments.CQRSTemplate.Features.Product.Command.DeleteProduct;
using AspNetAssignments.CQRSTemplate.Features.Product.Command.UpdateProduct;
using AspNetAssignments.CQRSTemplate.Features.Product.Query.GetAllProducts;
using AspNetAssignments.CQRSTemplate.Features.Product.Query.GetProductById;

namespace AspNetAssignments.CQRSTemplate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ISender _sender;

        public ProductController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var products = await _sender.Send(new GetAllProductsQuery(), cancellationToken);
            return Ok(products);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var product = await _sender.Send(new GetProductByIdQuery(id), cancellationToken);
            return product is not null ? Ok(product) : NotFound();
        }

        [HttpPost("create-product")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command,
            CancellationToken cancellationToken)
        {
            var productId = await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = productId }, new { Id = productId });
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command,
            CancellationToken cancellationToken)
        {
            if (id != command.Id)
            {
                return BadRequest("ID in URL does not match ID in body.");
            }

            var updated = await _sender.Send(command, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var delete = await _sender.Send(new DeleteProductCommand(id), cancellationToken);
            return delete ? NoContent() : NotFound();
        }
    }
}
