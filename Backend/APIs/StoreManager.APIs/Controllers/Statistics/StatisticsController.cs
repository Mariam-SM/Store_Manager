using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.CQRS.Statistics.Querires.GetStatisticsQuery;
using StoreManager.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.APIs.Controllers.Controllers.Statistics
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = (AppClaims.StatisticsView))]

        public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetStatisticsQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
