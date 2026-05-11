using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Statistics;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Statistics.Querires.GetStatisticsQuery
{
    public class GetStatisticsQuery : IRequest<Result<StatisticsResponse>>
    {
    }
}
