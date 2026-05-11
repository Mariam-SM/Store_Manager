using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Users;
using StoreManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        public CreateUserCommandHandler
            (UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager, 
            IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<Result<UserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // check if user with the same email already exists
            var existingUser = await _userManager.FindByEmailAsync(request.Contract.Email);
            if (existingUser != null)
                return Result<UserResponse>.Failure($"User with email '{request.Contract.Email}' already exists.", 400);

            // check if all roles exist
            foreach (var roleName in request.Contract.Roles)
            {
                var roleExists = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                    return Result<UserResponse>.Failure($"Role '{roleName}' does not exist.", 403);
            }

            // create new user
            var user = new ApplicationUser
            {
                FullName = request.Contract.FullName,
                Email = request.Contract.Email,
                UserName = request.Contract.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, request.Contract.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserResponse>.Failure($"Failed to create user. Errors: {errors}", 400);
            }

            // assign all roles to user
            await _userManager.AddToRolesAsync(user, request.Contract.Roles);

            var userResponse = _mapper.Map<UserResponse>(user);
            userResponse.Roles = request.Contract.Roles;

            return Result<UserResponse>.Success(userResponse, "User created successfully");
        }
    }
}
