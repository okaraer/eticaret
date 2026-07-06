using System.Text;
using System.Text.Json;
using ECommerce.Application.Abstractions.CurrentUser;
using ECommerce.Application.Abstractions.Identity;
using ECommerce.Application.Abstractions.Security;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Auth;
using ECommerce.Infrastructure.Authorization;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IProductScraperService, ProductScraperService>();

        services.AddAuthentication(options =>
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
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
            };

            options.Events = new JwtBearerEvents
            {
                OnForbidden = async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/problem+json";

                    var message = "Bu iþlem için yetkiniz bulunmuyor.";
                    var payload = new
                    {
                        type = "https://tools.ietf.org/html/rfc9110",
                        title = message,
                        status = StatusCodes.Status403Forbidden,
                        errors = new Dictionary<string, string[]> { [string.Empty] = [message] },
                        traceId = context.HttpContext.TraceIdentifier
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
                },
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/problem+json";

                    var message = "Bu islem icin giris yapmaniz gerekiyor. Giris yaptiktan sonra kaldiginiz yerden devam edebilirsiniz.";
                    var payload = new
                    {
                        type = "https://tools.ietf.org/html/rfc9110",
                        title = message,
                        status = StatusCodes.Status401Unauthorized,
                        errors = new Dictionary<string, string[]> { [string.Empty] = [message] },
                        traceId = context.HttpContext.TraceIdentifier
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
                }
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("OrderOwnerPolicy", policy =>
                policy.Requirements.Add(new OrderOwnerRequirement()));
        });

        services.AddScoped<IAuthorizationHandler, OrderAuthorizationHandler>();

        services.AddHealthChecks();

        return services;
    }
}
