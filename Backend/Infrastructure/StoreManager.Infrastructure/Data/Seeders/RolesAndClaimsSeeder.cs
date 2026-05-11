using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StoreManager.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace StoreManager.Infrastructure.Data.Seeders
{
    public static class RolesAndClaimsSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var roles = new List<string>
            {
                AppRoles.ProjectManager,
                AppRoles.Supervisor,
                AppRoles.WarehouseManager
            };


            foreach (var role in roles)
            {
                var exist = await roleManager.RoleExistsAsync(role);
                if (!exist)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var roleClaims = new Dictionary<string, List<string>>
                  {
                        { AppRoles.ProjectManager, new List<string>
                            {
                            AppClaims.ProductsView,
                            AppClaims.ProductsCreate,
                            AppClaims.ProductsDelete,
                            AppClaims.ProductsChangeStatus,
                            AppClaims.ProductsStatusHistories,
                            AppClaims.UsersCreate,
                            AppClaims.UsersView,
                            AppClaims.StatisticsView

                        }   },

                        { AppRoles.Supervisor, new List<string>
                           {
                            AppClaims.ProductsView,
                            AppClaims.ProductsCreate,
                            AppClaims.ProductsChangeStatus,
                            AppClaims.ProductsStatusHistories,
                            AppClaims.StatisticsView
                           }
                        },
                        { AppRoles.WarehouseManager, new List<string>
                           {
                            AppClaims.ProductsView,
                            AppClaims.ProductsCreate,
                            AppClaims.ProductsChangeStatus
                           }
                        }
                  };


            foreach (var role in roles)
            {
                var identityRole = await roleManager.FindByNameAsync(role);

                if (identityRole == null)
                    continue;

                var claims = roleClaims[role];

                var existingClaims = await roleManager.GetClaimsAsync(identityRole);

                foreach (var claim in claims)
                {
                    var alreadyExists = existingClaims.Any
                          (c => c.Type == "permission" && c.Value == claim);

                    if (!alreadyExists)
                    {
                        await roleManager.AddClaimAsync
                            (identityRole, new Claim("permission", claim));
                    }
                }
            }
        }
    }
}

