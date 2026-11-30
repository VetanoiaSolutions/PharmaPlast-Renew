using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Pharmaplast.Application.DTOs.Auth;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.ApplicationUserEntities;
using Pharmaplast.Domain.Setting;

namespace Pharmaplast.Application.Services
{
    public class AuthService(
        UserManager<ApplicationUser> userManager,
        IValidator<LoginRequest> loginValidator,
        IOptions<JWT> jwtOptions) : IAuthService
    {
        private readonly JWT _jwt = jwtOptions.Value;

        public async Task<ServiceResult<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var validation = await loginValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return ServiceResult<LoginResponse>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            // Email field accepts email OR username
            var user = await userManager.FindByEmailAsync(request.Email)
                       ?? await userManager.FindByNameAsync(request.Email);

            // Same message for "no user" and "wrong password" => no account enumeration
            if (user == null || !user.IsActive || !await userManager.CheckPasswordAsync(user, request.Password))
                return ServiceResult<LoginResponse>.Fail("Invalid email or password");

            var roles = await userManager.GetRolesAsync(user);
            var expires = DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes);

            return ServiceResult<LoginResponse>.Success(new LoginResponse
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                Token = CreateToken(user, roles, expires),
                ExpiresAtUtc = expires,
                Roles = roles.ToList()
            });
        }

        private string CreateToken(ApplicationUser user, IList<string> roles, DateTime expiresUtc)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName ?? ""),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new("uid", user.Id)                         // controllers read the current user id from this claim
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: expiresUtc,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
