using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.Contracts.Product;
using StoreManager.Application.CQRS.Products.Commands.ChangeProductStatus;
using StoreManager.Application.CQRS.Products.Commands.CreateProduct;
using StoreManager.Application.CQRS.Products.Commands.DeleteProduct;
using StoreManager.Application.CQRS.Products.Queries.GetAllProducts;
using StoreManager.Application.CQRS.Products.Queries.GetProductById;
using StoreManager.Domain.Constants;


namespace StoreManager.APIs.Controllers.Controllers.Product
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IMediator mediator) : ControllerBase
    {

        [HttpPost]
        [Authorize(Policy = AppClaims.ProductsCreate)]
        public async Task<IActionResult> Create(CreateProductCommand command)
        {
            var result = await mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }


        [HttpDelete("{id:Guid}")]
        [Authorize(Policy = AppClaims.ProductsDelete)]

        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProductCommand(id);

            var result = await mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{id:Guid}/change-status")]
        [Authorize(Policy = AppClaims.ProductsChangeStatus)]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeProductStatusContract request)
        {
            var changeStatusCommand = new ChangeProductStatusCommand(id, request.NewStatus);
            var result = await mediator.Send(changeStatusCommand);
            return StatusCode(result.StatusCode, result);

        }

        [HttpGet]
        [Authorize(Policy = AppClaims.ProductsView)]
        public async Task<IActionResult> GetAll([FromQuery] GetAllProductContract contract)
        {
            var result = await mediator.Send(new GetAllProductsQuery (contract));
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:Guid}")]
        [Authorize(Policy = AppClaims.ProductsView)]

        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProductByIdQuery(id);
            var result = await mediator.Send(query);
            return StatusCode(result.StatusCode, result);

        }
    }
}

