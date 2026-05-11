using MediatR;
using Microsoft.AspNetCore.Identity;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using StoreManager.Application.CQRS.Auth.Commands.Login;
using StoreManager.Application.Interfaces;
using StoreManager.Application.Response.Auth;
using StoreManager.Domain.Entities;
using System.Security.Claims;

namespace StoreManager.Application.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenGenerator _tokenGenerator;

        public LoginCommandHandler(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ITokenGenerator tokenGenerator)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<Result<LoginResponse>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {

            // 1. Check user
            var user = await _userManager.FindByEmailAsync(request.Contract.Email);
            if (user is null)
                return Result<LoginResponse>.Failure("Invalid credentials.", 401);

            // 2. Check active
            if (!user.IsActive)
                return Result<LoginResponse>.Failure("Account is inactive.", 401);

            // 3. Check password
            var isValid = await _userManager.CheckPasswordAsync(user, request.Contract.Password);
            if (!isValid)
                return Result<LoginResponse>.Failure("Invalid credentials.", 401);

            // 4. Get roles & claims
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = await _userManager.GetClaimsAsync(user);

            // --. Parallel calls for roles
            var roleEntities = await Task.WhenAll(
                roles.Select(r => _roleManager.FindByNameAsync(r))
            );

            var roleClaims = new List<Claim>();

            foreach (var roleEntity in roleEntities.Where(r => r != null))
            {
                var claims = await _roleManager.GetClaimsAsync(roleEntity!);
                roleClaims.AddRange(claims);
            }

            // Merge all claims
            var allClaims = userClaims.Concat(roleClaims).ToList();

            // 5. Generate token
            var (token, expiresAt) = await _tokenGenerator.GenerateTokenAsync(
                user,
                roles,
                allClaims
            );


            var response = new LoginResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Roles = roles.ToList(),
                Claims = allClaims.Select(c => c.Value).ToList(),
                Token = token,
                ExpiresAt = expiresAt
            };

            return Result<LoginResponse>.Success(response, "Login successful");
        }
    }
}