using Education_Lms.Domain.Entities.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.Interfaces.Repositories.Master
{
    public interface IUserMasterRepository
    {
        Task<bool> ExistsByUserEmailAsync(string emailId, Guid? userId = null, CancellationToken cancellationToken = default);
        Task<bool> ExistsByUserPhoneAsync(string phoneNo, Guid? userId = null, CancellationToken cancellationToken = default);

        Task<UserMaster?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<UserMaster>> GetAllUserAsync(CancellationToken cancellationToken = default);
        Task AddUserAsync(UserMaster user, CancellationToken cancellationToken = default);
        void UpdateUser(UserMaster user);
        void DeleteUser(UserMaster user);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
