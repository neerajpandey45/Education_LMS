using System.Security.Cryptography;

namespace Education_Lms.Infrastructure.Security
{
    public class RefreshTokenGenerator
    {
        public string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }
    }
}