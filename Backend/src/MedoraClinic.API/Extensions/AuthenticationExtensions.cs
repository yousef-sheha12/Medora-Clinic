using System.Security.Claims;
using System.Text;
using MedoraClinic.Application.Common;
using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Infrastructure.Services.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MedoraClinic.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration is missing.");

        if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            throw new InvalidOperationException("Jwt:Key must contain at least 32 bytes.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

                        if (!int.TryParse(userIdValue, out var userId))
                        {
                            context.Fail("Token is missing a valid user identifier.");
                            return;
                        }

                        var repository = context.HttpContext.RequestServices
                            .GetRequiredService<IAuthRepository>();

                        var user = await repository.GetUserByIdAsync(userId,context.HttpContext.RequestAborted);

                        if (user is null || user.IsBlocked)
                        {
                            context.Fail("User account is not active.");
                        }
                    },

                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json; charset=utf-8";

                        var failure = ApiResponse<object>.Failure(
                            "يجب تسجيل الدخول للوصول إلى هذا المورد.",
                            statusCode: StatusCodes.Status401Unauthorized);
                        failure.TraceId = context.HttpContext.TraceIdentifier;

                        await context.Response.WriteAsJsonAsync(failure);
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json; charset=utf-8";

                        var failure = ApiResponse<object>.Failure(
                            "ليس لديك صلاحية للوصول إلى هذا المورد.",
                            statusCode: StatusCodes.Status403Forbidden);
                        failure.TraceId = context.HttpContext.TraceIdentifier;

                        await context.Response.WriteAsJsonAsync(failure);
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
