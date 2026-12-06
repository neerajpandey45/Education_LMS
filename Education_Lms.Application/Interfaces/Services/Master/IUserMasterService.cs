using Education_Lms.Application.DTOs.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.Interfaces.Services.Master
{
    public interface IUserMasterService
    {
        Task<UserMasterResponse> InsertUpdateUserAsync(UserMasterRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<UserMasterResponse>> GetAllUserAsync(CancellationToken cancellationToken = default);
        Task<UserMasterDetailsResponse?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
