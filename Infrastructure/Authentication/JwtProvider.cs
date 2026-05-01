using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Abstractions;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

internal sealed class JwtProvider : IJwtProvider
{
    private readonly JwtOptions _options;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    public JwtProvider(IOptions<JwtOptions> options, IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _options = options.Value;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public string GenerateToken(ApplicationUser member)
    {
        int Days = int.Parse(_configuration["TokenExpire:Days"]);
        int Hour = int.Parse(_configuration["TokenExpire:Hour"]);
        int Mintus =int.Parse (_configuration["TokenExpire:Mintus"]);
        var expireTimeInMinutes = (Days * 24 * 60) + (Hour * 60) + Mintus;
        //    var roleClaims = member.UserRoles
        //.Select(ur => new Claim(ClaimTypes.Role, ur.Role.Name)) // Extract role names
        //.ToList();
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, member.Id.ToString()),  // Standard user ID
            new Claim(JwtRegisteredClaimNames.Email, member.Email), // Email
            new Claim(ClaimTypes.Name, member.FullName), // User full name
            //new Claim(ClaimTypes.Role, member.UserRoles.Role.Name),
            new Claim(JwtRegisteredClaimNames.Iss, _options.Issuer), // Issuer claim
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64), // Issued at
            new Claim(JwtRegisteredClaimNames.Nbf, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64), // Not before
            new Claim(JwtRegisteredClaimNames.Exp, DateTimeOffset.UtcNow.AddMinutes(expireTimeInMinutes).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64) // Expiry
        }.Concat(member.UserRoles.Select(ur => new Claim(ClaimTypes.Role, ur.Role.Name))).ToList();
        //claims.AddRange(roleClaims); // ✅ Works now!

        // 🔹 Get the user's role
        var role = member.UserRoles.FirstOrDefault()?.Role;

        if (role != null)
        {
            //claims.Add(new Claim(ClaimTypes.Role, role.Name));

            // 🔹 Fetch permissions by querying RolePermissions & Permissions
            var permissions =  _unitOfWork.Permissions
                .Query() // Use Query() instead of direct Where
                .Where(p => _unitOfWork.RolePermissions
                    .Query() // Use Query() on RolePermissions as well
                    .Any(rp => rp.RoleId == role.Id && rp.PermissionId == p.Id)) // Filter by RoleId
                .ToListAsync().Result;

            // 🔹 Add permission claims
            claims.AddRange(permissions.Select(p => new Claim("Permission", p.Name)));
        }


        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),  // Token expires in 1 hour
            signingCredentials: signingCredentials);


        string tokenValue = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return tokenValue;
    }

    
}
