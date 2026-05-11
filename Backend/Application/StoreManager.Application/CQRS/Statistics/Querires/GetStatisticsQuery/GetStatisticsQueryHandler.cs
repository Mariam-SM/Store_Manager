// GetStatisticsQueryHandler.cs
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using StoreManager.Application.Common.Results;
using StoreManager.Application.CQRS.Statistics.Querires.GetStatisticsQuery;
using StoreManager.Application.Response.Statistics;
using StoreManager.Domain.Entities;

namespace StoreManager.Application.CQRS.Statistics.Queries.GetStatistics;

public class GetStatisticsQueryHandler(
    IApplicationDbContext context,
    UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetStatisticsQuery, Result<StatisticsResponse>>
{
    public async Task<Result<StatisticsResponse>> Handle(
        GetStatisticsQuery request,
        CancellationToken cancellationToken)
    {

        // -- Products
        var productStats = await context.Products
            .GroupBy(_ => 1)
            .Select(p => new ProductStatistics
            {
                Total = p.Count(),
                Available = p.Count(p => p.Status == ProductStatus.Available),
                OutOfStock = p.Count(p => p.Status == ProductStatus.OutOfStock),
                Discontinued = p.Count(p => p.Status == ProductStatus.Discontinued),
            })
            .FirstOrDefaultAsync(cancellationToken) ?? new ProductStatistics();

        // -- ProductStatusHistories
        var totalStatusChanges = await context.ProductStatusHistories.CountAsync(cancellationToken);

        // -- Users 
        var allUsers = await userManager.Users
            .GroupBy(_ => 1) // deal with the table all as one
            .Select(u => new UserStatistics
            {
                Total = u.Count(),
                Active = u.Count(u => u.IsActive),
                Inactive = u.Count(u => !u.IsActive),
            }).FirstOrDefaultAsync(cancellationToken)?? new UserStatistics();

        // -- Response 
        var result = new StatisticsResponse
        {
            Products = productStats,
            StatusChanges = new StatusChangeStatistics{ Total = totalStatusChanges },
            Users = allUsers
        };

        return Result<StatisticsResponse>.Success(result, "Statistics retrieved successfully");
    }
}