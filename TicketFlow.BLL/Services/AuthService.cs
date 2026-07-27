using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TicketFlow.Common.Dtos;
using TicketFlow.Common.Models;
using TicketFlow.DAL.Data;

namespace TicketFlow.BLL.Services
{
    public class AuthService
    {
        private readonly TicketFlowDbContext _dbContext;
        private readonly string _jwtSecret;
        public AuthService(TicketFlowDbContext dbContext,string jwtSecret)
        {
            _dbContext = dbContext;
            _jwtSecret = jwtSecret;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // Check if the user already exists
            var existingUser = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email || u.UserName == registerDto.Username);
            if (existingUser != null)
            {
                throw new Exception("User with the same email or username already exists.");
            }
            // Create a new user
            var newUser = new User
            {
                UserName = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password) // Hash the password
            };
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();
            // Generate a token (for simplicity, we'll just return a dummy token here)
            var token = GenerateJwtToken(newUser);
            return new AuthResponseDto
            {
                Token = token,
                Username = newUser.UserName,
                Email = newUser.Email
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            // Find the user by email
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid email or password.");
            }
            // Generate a token (for simplicity, we'll just return a dummy token here)
            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                Token = token,
                Username = user.UserName,
                Email = user.Email
            };
        }  
        
        private string GenerateJwtToken(User user)
        {
            var claims = new[]
           {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
