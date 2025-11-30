using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Miko.Domain.Core._common.Entities;
using Miko.Domain.Core.UserAgg.Contracts;
using Miko.Domain.Core.UserAgg.Dtos;
using Miko.Domain.Core.UserAgg.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Services.UserAgg
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;

        public UserService(UserManager<User> userManager, SignInManager<User> signInManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            
        }
        public async Task<Result<UserRegisterDto>> Register(UserRegisterDto model, CancellationToken cancellationToken)
        {
            var existingUserByMobile = await _userManager.Users.FirstOrDefaultAsync(u => u.Mobile == model.Mobile, cancellationToken);
            if (existingUserByMobile !=null)
            {
                return Result<UserRegisterDto>.Failure("This user with this phonenumber is already in your system! please try again.");
            }
            var user = new User
            {
                Mobile = model.Mobile,
                //PasswordHash = model.Password, آیدنتیتی خودش هش میکنه پسورد رو
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName
            };
            var result = await _userManager.CreateAsync(user, model.Password);//identity role رو وقتی ست میکنم که ازم بخوان و چندتا نقش داشته باشم
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserRegisterDto>.Failure("creating user has failed");
            }
            return Result<UserRegisterDto>.Success("creating user was successful");
           

        }
        public async Task<Result<UserLoginResponseDto>> Login(UserLoginDto model, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return Result<UserLoginResponseDto>.Failure("user not found..logged in failed");
            var loginResult = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!loginResult.Succeeded)
                return Result<UserLoginResponseDto>.Failure("incorrect password ");

            var token = GenerateJwtToken(user, out DateTime expiresAt);

            var response = new UserLoginResponseDto
            {
                Token = token,
                ExpireAt = expiresAt,
                FullName = $"{user.FirstName} {user.LastName}"
            };

            return Result<UserLoginResponseDto>.Success("Logged in was successfully",response);

        }
        private string GenerateJwtToken(User user, out DateTime expiresAt)
        {
            var jwtConf = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConf["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiry = DateTime.UtcNow.AddMinutes(double.Parse(jwtConf["ExpiresInMinutes"]));
            expiresAt = expiry;

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? ""),
        new Claim("mobile", user.PhoneNumber ?? ""),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };

            // Add roles if needed:
            var roles = _userManager.GetRolesAsync(user).Result;
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer: jwtConf["Issuer"],
                audience: jwtConf["Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
