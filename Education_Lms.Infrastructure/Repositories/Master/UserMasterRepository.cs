using Education_Lms.Application.Interfaces.Repositories.Master;
using Education_Lms.Domain.Entities.Master;
using Education_Lms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Infrastructure.Repositories.Master
{
    public class UserMasterRepository : IUserMasterRepository
    {
        private readonly Education_LmsDbContext _context;

        public UserMasterRepository(Education_LmsDbContext context)
        {
            _context = context;
        }

        #region UserMaster

        public async Task<bool> ExistsByUserEmailAsync(string emailId, Guid? userId = null, CancellationToken cancellationToken = default)
        {
            return await _context.UserMaster.AnyAsync(x => x.EmailID == emailId && x.UserID != userId, cancellationToken);
        }

        public async Task<bool> ExistsByUserPhoneAsync(string phoneNo, Guid? userId = null, CancellationToken cancellationToken = default)
        {
            return await _context.UserMaster.AnyAsync(x => x.PhoneNo == phoneNo && x.UserID != userId, cancellationToken);
        }
        public async Task<UserMaster?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserMaster
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserID == userId, cancellationToken);
        }

        public async Task<IReadOnlyList<UserMaster>> GetAllUserAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserMaster.AsNoTracking().OrderBy(x => x.EmailID) .ToListAsync(cancellationToken);
        }

        public async Task AddUserAsync(UserMaster user, CancellationToken cancellationToken = default)
        {
            await _context.UserMaster.AddAsync(user, cancellationToken);
        }

        public void UpdateUser(UserMaster user)
        {
            _context.UserMaster.Update(user);
        }

        public void DeleteUser(UserMaster user)
        {
            _context.UserMaster.Remove(user);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion UserMaster
    }
}