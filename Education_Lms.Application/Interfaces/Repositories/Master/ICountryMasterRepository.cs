using Education_Lms.Domain.Entities.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.Interfaces.Repositories.Master
{

    #region CountryMaster
    public interface ICountryMasterRepository  
    {
        Task<bool> ExistsByCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default);

        Task<CountryMaster?> GetByIdAsync(Guid countryId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CountryMaster>> GetAllAsync(CancellationToken cancellationToken = default);

        Task AddAsync(CountryMaster country, CancellationToken cancellationToken = default);

        void Update(CountryMaster country);

        void Delete(CountryMaster country);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        #endregion CountryMaster
    }
}
