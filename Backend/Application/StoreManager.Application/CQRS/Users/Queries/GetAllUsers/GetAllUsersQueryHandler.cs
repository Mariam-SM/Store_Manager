using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Users;
using StoreManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Queries.GetAllUsers
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<PaginationResult<UserResponse>>>
    {
   
        private readonly IApplicationDbContext _dbContext;
        public GetAllUsersQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<PaginationResult<UserResponse>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.UsersWithRoles.AsQueryable().AsNoTracking();

            // Filtering
            if (!string.IsNullOrWhiteSpace(request.Contract.Role))
                query = query.Where(u => u.RoleNames != null && u.RoleNames.Contains(request.Contract.Role));

            if (!string.IsNullOrWhiteSpace(request.Contract.FullName))
                query = query.Where(u => u.FullName.Contains(request.Contract.FullName));

            if (!string.IsNullOrWhiteSpace(request.Contract.Email))
                query = query.Where(u => u.Email!.Contains(request.Contract.Email));

            query = query.OrderByDescending(u => u.CreatedAt);

            // Total count before pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // Pagination
            var users = await query
                .Skip((request.Contract.PageIndex - 1) * request.Contract.PageSize)
                .Take(request.Contract.PageSize)
                .ToListAsync(cancellationToken);

            var mappedUsers = users.Select(u => new UserResponse
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email!,
                Roles = string.IsNullOrEmpty(u.RoleNames) ? new List<string>() : u.RoleNames.Split(',').ToList(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });

            var paginatedResult = new PaginationResult<UserResponse>(
                mappedUsers.ToList(),
                totalCount,
                request.Contract.PageIndex,
                request.Contract.PageSize
            );

            return Result<PaginationResult<UserResponse>>.Success(paginatedResult);
        }
    }
}
