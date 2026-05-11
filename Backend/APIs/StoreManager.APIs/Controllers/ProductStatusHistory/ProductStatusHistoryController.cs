using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.CQRS.ProductStatusHistories.Queries.GetAllProductStatusHistories;
using StoreManager.Domain.Constants;

namespace StoreManager.APIs.Controllers.Controllers.ProductStatusHistory
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductStatusHistoryController
        (IMediator mediator) 
        : ControllerBase
    {


        [HttpGet]
        [Authorize(Policy = AppClaims.ProductsStatusHistories)]
        public async Task<IActionResult> GetAllProductHistories([FromQuery] GetProductStatusHistoriesQuery query)
        {
            var result = await mediator.Send(query);
            return StatusCode(result.StatusCode, result);
        }
    }

}
