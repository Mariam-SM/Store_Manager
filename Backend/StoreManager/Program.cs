using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using StoreManager.Application;
using StoreManager.Application.Common;
using StoreManager.Application.Common.Behaviors;
using StoreManager.Application.CQRS.Products.Commands.CreateProduct;
using StoreManager.Application.Interfaces;
using StoreManager.Application.Mapping;
using StoreManager.Domain.Constants;
using StoreManager.Domain.Entities;
using StoreManager.Infrastructure;
using StoreManager.Infrastructure.Auth;
using StoreManager.Infrastructure.Data;
using StoreManager.Infrastructure.Data.Seeders;
using StoreManager.Infrastructure.Interceptors;
using StoreManager.Infrastructure.Middleware;
using StoreManager.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

#region Controllers

builder.Services.AddControllers();

#endregion

#region OpenAPI & Scalar

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "StoreManager API";
        document.Info.Version = "v1";
        return Task.CompletedTask;
    });
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<BearerAuthOperationTransformer>();
});

#endregion

#region Database & Interceptors

builder.Services.AddScoped<AuditInterceptor>();

builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(sp.GetRequiredService<AuditInterceptor>());
});

builder.Services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

builder.Services.AddHttpContextAccessor();

#endregion

#region Identity

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

#endregion

#region AutoMapper

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
}, typeof(MappingProfile).Assembly);

#endregion

#region MediatR & FluentValidation

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(CreateProductCommand).Assembly);

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

#endregion

#region Application Services

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITokenGenerator, JwtTokenGenerator>();

#endregion

#region JWT Authentication

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],

        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        IssuerSigningKey = signingKey,
        IssuerSigningKeys = [signingKey],
    };

    // Scalar sometimes sends "Authorization: Bearer <jwt>, Bearer" (extra scheme). That makes the raw
    // credential invalid for signature validation → 401. Also handle empty "Bearer" probes.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(authHeader))
                return Task.CompletedTask;

            const string prefix = "Bearer ";
            if (!authHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return Task.CompletedTask;

            var remainder = authHeader.AsSpan(prefix.Length).Trim().Trim('"');
            if (remainder.Length == 0)
            {
                context.Request.Headers.Authorization = StringValues.Empty;
                return Task.CompletedTask;
            }

            // RFC 7235 allows multiple challenges; some clients incorrectly append ", Bearer".
            var comma = remainder.IndexOf(',');
            if (comma >= 0)
                remainder = remainder[..comma].Trim().Trim('"');

            var token = remainder.ToString();
            while (token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                token = token[prefix.Length..].Trim().Trim('"');

            if (string.IsNullOrEmpty(token))
            {
                context.Request.Headers.Authorization = StringValues.Empty;
                return Task.CompletedTask;
            }

            context.Token = token;
            context.Request.Headers.Authorization = $"{prefix}{token}";
            return Task.CompletedTask;
        },
    };
});

#endregion

#region Authorization Policies

builder.Services.AddAuthorization(options =>
{
    // ========== Products ==========
    options.AddPolicy(AppClaims.ProductsView, policy =>
        policy.RequireClaim("permission", AppClaims.ProductsView));

    options.AddPolicy(AppClaims.ProductsCreate, policy =>
        policy.RequireClaim("permission", AppClaims.ProductsCreate));

    options.AddPolicy(AppClaims.ProductsDelete, policy =>
        policy.RequireClaim("permission", AppClaims.ProductsDelete));

    options.AddPolicy(AppClaims.ProductsChangeStatus, policy =>
        policy.RequireClaim("permission", AppClaims.ProductsChangeStatus));

    // ========== ProductStatusHistories ==========
    options.AddPolicy(AppClaims.ProductsStatusHistories, policy =>
        policy.RequireClaim("permission", AppClaims.ProductsStatusHistories));


    // ========== Users ==========
    options.AddPolicy(AppClaims.UsersView, policy =>
        policy.RequireClaim("permission", AppClaims.UsersView));

    options.AddPolicy(AppClaims.UsersCreate, policy =>
        policy.RequireClaim("permission", AppClaims.UsersCreate));

    // ========== Statistics ==========
    options.AddPolicy(AppClaims.StatisticsView, policy =>
        policy.RequireClaim("permission", AppClaims.StatisticsView));

    // ========== Multi-Role ==========
    options.AddPolicy("ManagerOrSupervisor", policy =>
        policy.RequireRole(AppRoles.ProjectManager, AppRoles.Supervisor));
});

#endregion

#region Allow for Frontend Project
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
    policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",
                "http://192.168.1.14:4200",
                "http://192.168.1.14"
              )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

#endregion
// ===================== Build =====================

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<UpdateStatusCodeMiddleware>();

#region Development Tools

//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//    app.MapScalarApiReference(options =>
//    {
//        options.Title = "StoreManager API";
//        options.Theme = ScalarTheme.DeepSpace;
//        options.AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme);
//    });
//}

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "StoreManager API";
    options.Theme = ScalarTheme.DeepSpace;
    options.AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme);
});

#endregion

#region Seeders

using (var scope = app.Services.CreateScope())
{
    await RolesAndClaimsSeeder.SeedAsync(scope.ServiceProvider);
    await AdminUserSeeder.SeedAsync(scope.ServiceProvider, builder.Configuration);
}

#endregion



app.Use(async (ctx, next) =>
{
    var auth = ctx.Request.Headers.Authorization.ToString();

    Console.WriteLine("➡ PATH: " + ctx.Request.Path);
    Console.WriteLine("➡ AUTH: " + (string.IsNullOrEmpty(auth) ? "(empty)" : auth));

    await next();
});

#region Middleware Pipeline


app.UseCors("AllowFrontend");

//app.UseHttpsRedirection();


app.Use(async (ctx, next) =>
{
    var authHeader = ctx.Request.Headers["Authorization"].ToString();
    Console.WriteLine("Authorization Header: " + authHeader);
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();