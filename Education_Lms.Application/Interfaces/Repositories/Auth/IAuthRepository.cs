using Education_Lms.Domain.Entities.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.Interfaces.Repositories.Auth
{
    public interface IAuthRepository
    {
        Task<UserMaster?> GetUserByEmailAsync(string emailID);

        Task<string?> GetRoleNameByIdAsync(Guid roleID);
    }
}
