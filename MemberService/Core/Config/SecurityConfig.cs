using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MemberService.Core.Config;

public static class SecurityConfig
{
    public static IServiceCollection AddMemberServiceSecurity(this IServiceCollection services,
 IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = "http://localhost:8080/realms/service-app-realm";
                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    ValidateIssuer = true,
                    ValidIssuers =
                    [
                        "http://localhost:8080/realms/service-app-realm",
                        "http://keycloak:8080/realms/service-app-realm"
                    ],
                    NameClaimType = ClaimTypes.NameIdentifier, // Maps 'sub' to NameIdentifier
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
                        if (claimsIdentity == null) return Task.CompletedTask;

                        // Map Keycloak "realm_access" -> "roles" to .NET Claims
                        var realmAccess = claimsIdentity.FindFirst("realm_access");
                        if (realmAccess != null)
                        {
                            try
                            {
                                using var doc = JsonDocument.Parse(realmAccess.Value);
                                if (doc.RootElement.TryGetProperty("roles", out var rolesElement) &&
                                    rolesElement.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var role in rolesElement.EnumerateArray())
                                    {
                                        var roleName = role.GetString();
                                        if (!string.IsNullOrEmpty(roleName))
                                        {
                                            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                // Ignore parsing errors
                            }
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}