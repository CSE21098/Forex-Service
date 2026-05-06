using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ForexService.DTOs.Auth;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using ForexService.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace ForexService.Services
{
    public class AuthService(
        IUserRepository userRepository,
        IConfiguration config,
        ILogger<AuthService> logger) : IAuthService
    {
        public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await userRepository.EmailExistsAsync(dto.Email))
                throw new ArgumentException("Email is already registered.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User"
            };

            await userRepository.AddAsync(user);
            logger.LogInformation("New user registered: {Email}", user.Email);
            return GenerateToken(user);
        }
        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await userRepository.GetByEmailAsync(dto.Email)
                ?? throw new UnauthorizedAccessException("Invalid email or password.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            logger.LogInformation("User logged in: {Email}", user.Email);
            return GenerateToken(user);
        }

        private TokenResponseDto GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiryHours = int.Parse(config["Jwt:ExpiryHours"] ?? "8");
            var expiresAt = DateTime.UtcNow.AddHours(expiryHours);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new TokenResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                ExpiresAt = expiresAt
            };
        }
    }
}
