using Education_Lms.Application.DTOs.Auth;
using Education_Lms.Application.Interfaces.Repositories.Auth;
using Education_Lms.Application.Interfaces.Services.Auth;
using BCrypt.Net;

namespace Education_Lms.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IAuthRepository authRepository,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _authRepository = authRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            // Step 1: Email validation
            if (string.IsNullOrWhiteSpace(request.EmailID))
                throw new UnauthorizedAccessException("Please enter email ID.");

            // Step 2: Password validation
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new UnauthorizedAccessException("Please enter password.");

            // Step 3: Get user by email
            var user = await _authRepository.GetUserByEmailAsync(request.EmailID);

            if (user == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            // Step 4: Check active user
            if (!user.IsActive)
                throw new UnauthorizedAccessException("Your account is inactive.");

            // Step 5: Verify password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            // Step 6: Get role name
            var role = await _authRepository.GetRoleNameByIdAsync(user.UserRoleID);

            if (string.IsNullOrWhiteSpace(role))
                throw new UnauthorizedAccessException("User role not found.");

            // Step 7: Generate token
            var passwordChangedDate = user.PasswordChangedDate?? DateTime.MinValue;
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            var token = _jwtTokenGenerator.GenerateToken(
                user.UserID!.Value,
                user.EmailID!,
                role,
                expiresAt,
                passwordChangedDate
            );

            // Step 8: Return response
            return new LoginResponse
            {
                Message = "Login successful.",
                AccessToken = token,
                ExpiresAt = expiresAt,
                Role = role
            };
        }
    }
}