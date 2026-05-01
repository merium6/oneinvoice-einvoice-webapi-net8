using System.Text;
using Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace WebApi.OptionsSetup;

public class JwtBearerOptionsSetup : IPostConfigureOptions<JwtBearerOptions>
{
    private readonly JwtOptions _jwtOptions;

    public JwtBearerOptionsSetup(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }

    public void PostConfigure(string? name, JwtBearerOptions options)
    {
        //options.TokenValidationParameters.ValidIssuer = _jwtOptions.Issuer;
        //options.TokenValidationParameters.ValidAudience = _jwtOptions.Audience;
        //options.TokenValidationParameters.IssuerSigningKey =
        //    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true, // Ensure token expiration is checked
            ValidateIssuerSigningKey = true,

            ValidIssuer = _jwtOptions.Issuer,
            ValidAudience = _jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),

            ClockSkew = TimeSpan.Zero // Ensure tokens expire exactly at their set time
        };

        // Log errors for better debugging
        //options.Events = new JwtBearerEvents
        //{
        //    OnAuthenticationFailed = context =>
        //    {
        //        Console.WriteLine($"❌ JWT Authentication Failed: {context.Exception.Message}");
        //        return Task.CompletedTask;
        //    },
        //    OnMessageReceived = context =>
        //    {
        //        Console.WriteLine($"🔹 JWT Token Received: {context.Token}");
        //        return Task.CompletedTask;
        //    }
        //};
    }
}
