using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.Interfaces.Services.Auth
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(
            Guid userId,
            string email,
            string role,
            DateTime expiresAt, DateTime passwordChangedDate);
    }
}
