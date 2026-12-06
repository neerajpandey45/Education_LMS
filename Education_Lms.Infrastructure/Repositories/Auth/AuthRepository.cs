using Education_Lms.Application.Interfaces.Repositories.Auth;
using Education_Lms.Domain.Entities.Master;
using Education_Lms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Education_Lms.Infrastructure.Repositories.Auth
{
    public class AuthRepository : IAuthRepository
    {
        private readonly Education_LmsDbContext _context;

        public AuthRepository(Education_LmsDbContext context)
        {
            _context = context;
        }

        public async Task<UserMaster?> GetUserByEmailAsync(string emailID)
        {
            return await _context.UserMaster.FirstOrDefaultAsync(x => x.EmailID == emailID);
        }

        public async Task<string?> GetRoleNameByIdAsync(Guid roleID)
        {
            return await _context.RoleMaster.Where(x => x.RoleID == roleID)
                .Select(x => x.RoleName).FirstOrDefaultAsync();
        }
    }
}