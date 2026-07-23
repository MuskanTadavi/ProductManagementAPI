using BCrypt.Net;
using ProductManagementAPI.DTOs.Auth;
using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.Helpers;
using ProductManagementAPI.Interfaces;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtService _jwtService;

        public AuthService(
            IAuthRepository authRepository,
            JwtService jwtService)
        {
            _authRepository = authRepository;
            _jwtService = jwtService;
        }

        public async Task<ResponseDto> LoginAsync(LoginDto loginDto)
        {
            // Find user by email
            var user = await _authRepository.GetUserByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = "Invalid Email or Password"
                };
            }

            // Verify password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                loginDto.Password,
                user.PasswordHash);

            if (!isPasswordValid)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = "Invalid Email or Password"
                };
            }

            // Generate JWT Token
            var token = _jwtService.GenerateToken(user);

            return new ResponseDto
            {
                Success = true,
                Message = "Login Successful",
                Data = new
                {
                    AccessToken = token,
                    Role = user.Role,
                    Name = user.Name,
                    Email = user.Email
                }
            };
        }
    }
}