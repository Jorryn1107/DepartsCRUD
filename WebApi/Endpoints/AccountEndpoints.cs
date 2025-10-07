using System;
using System.Security.Claims;
using System.Text;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace WebApi.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/account/login", [Tags("Web API - Accounts")](CredentialViewModel credential, IConfiguration configuration) =>
        {
            if (credential.ClientId == "web-app-001" && credential.ClientSecret == "zaqxsw123"
                || credential.ClientId == "web-app-002" && credential.ClientSecret == "zaqxsw123")
            {
                var claims = new List<Claim>();
                claims.Add(new Claim("Name", credential.ClientId));

                if (credential.ClientId == "web-app-001")
                {
                    claims.Add(new Claim("Role", "Admin"));
                }
                else
                {
                    claims.Add(new Claim("Role", "User"));
                }

                var expiresAt = DateTime.UtcNow.AddMinutes(30);
                return TypedResults.Ok(new
                {
                    access_token = CreateToken(claims, expiresAt, configuration),
                    expires_at = expiresAt
                });
            }
            else
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    { "ClientId or ClientSecret", new [] { "Invalid ClientId or ClientSecret" } },
                    { "ClientSecret", new [] { "Invalid ClientId or ClientSecret" } }
                }, statusCode: 401);
            }
        }).WithParameterValidation();
    }

    public static string CreateToken(IEnumerable<Claim> claims, DateTime expiresAt, IConfiguration configuration)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["ClientAuthentication:SecurityKey"]??string.Empty));
        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

        var claimsDictionary = new Dictionary<string, object>();
        foreach (var claim in claims)
        {
            claimsDictionary[claim.Type] = claim.Value;
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Claims = claimsDictionary,
            Expires = expiresAt,
            SigningCredentials = signingCredentials
        };
        var tokenHandler = new JsonWebTokenHandler();
        return tokenHandler.CreateToken(tokenDescriptor);
    }
}
