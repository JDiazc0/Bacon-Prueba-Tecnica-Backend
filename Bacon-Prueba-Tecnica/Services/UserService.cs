using Bacon_Prueba_Tecnica.DTOs.Renponses;
using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Models;
using System.Security.Claims;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace Bacon_Prueba_Tecnica.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Register a new user in database
        public async Task<ServiceResult<RegisterResponse>> RegisterAsync(RegisterRequest request)
        {
            // Check if user already exists
            var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
            if(existingUser != null)
            {
                return ServiceResult<RegisterResponse>.Error("User with this email already exists.");
            }

            // Hashing password with Bycrypt
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create new user
            var newUser = new User
            {
                Email = request.Email,
                Username = request.Username,
                Password = hashedPassword,
                Inventory = new List<string>() // Initialize with an empty inventory
            };

            await _userRepository.CreateUserAsync(newUser);

            var response = new RegisterResponse
            {
                Message = "User registered successfully"
            };

            return ServiceResult<RegisterResponse>.Ok(response, "User registered successfully");
        }

        // Login a user
        public async Task<ServiceResult<LoginResponse>> LoginAsync(LoginRequest request)
        {
            // Check if user exists
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            // If user does not exist or password is incorrect, return error response
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return ServiceResult<LoginResponse>.Error("Invalid Credentials");
            }

            // Generate JWT token
            var token = GenerateJWTToken(user);
            
            var response = new LoginResponse
            {
                AccessToken = token,
                UserId = user.Id,
                Message = "Login successful"
            };

            return ServiceResult<LoginResponse>.Ok(response, "Login successful");
        }

        private string GenerateJWTToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_KEY")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddHours(24); // Token Valid for 24 hours / 1 day

            var token = new JwtSecurityToken(
                issuer: Environment.GetEnvironmentVariable("JWT_ISSUER"),
                audience: Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
                claims: claims,
                expires: expires,
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

    }
}
