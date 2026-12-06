using Education_Lms.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Education_Lms.Api.Extensions
{
    public class JwtExtensions : JwtBearerEvents
    {
        private readonly Education_LmsDbContext _context;

        public JwtExtensions(Education_LmsDbContext context)
        {
            _context = context;
        }

        public override async Task TokenValidated(TokenValidatedContext context)
        {
            var userIdClaim = context.Principal?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var passwordChangedClaim = context.Principal?
                .FindFirst("PasswordChangedDate")?.Value;

            if (!Guid.TryParse(userIdClaim, out var userId) ||
                !long.TryParse(passwordChangedClaim, out var tokenTicks))
            {
                context.Fail("Invalid token.");
                return;
            }

            var user = await _context.UserMaster
                .AsNoTracking()
                .Where(x => x.UserID == userId)
                .Select(x => new
                {
                    x.PasswordChangedDate,
                    x.IsActive
                })
                .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

            if (user == null || !user.IsActive)
            {
                context.Fail("Invalid or inactive user.");
                return;
            }

            var currentTicks = user.PasswordChangedDate?.Ticks
                ?? DateTime.MinValue.Ticks;

            if (currentTicks != tokenTicks)
            {
                context.Fail("Token expired or revoked.");
            }
        }
    }
}