using MediatR;
using Microsoft.AspNetCore.Identity;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Users;
using StoreManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetUserByIdQueryHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user is null)
                return Result<UserResponse>.Failure($"User with id '{request.UserId}' not found.", 404);

            var roles = await _userManager.GetRolesAsync(user);

            return Result<UserResponse>.Success(new UserResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Roles = roles.ToList(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            }, "User retrieved successfully");
        }
    }
}
