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
    #region CountryMaster
    public class CountryMasterRepository : ICountryMasterRepository
    {
        private readonly Education_LmsDbContext _context;
        public CountryMasterRepository(Education_LmsDbContext context)
        {
            _context = context;
        }
        public async Task<bool> ExistsByCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default)
        {
            return await _context.CountryMaster.AnyAsync(x => x.CountryCode == countryCode, cancellationToken);
        }

        public async Task<CountryMaster?> GetByIdAsync(Guid countryId, CancellationToken cancellationToken = default)
        {
            return await _context.CountryMaster.AsNoTracking().FirstOrDefaultAsync(x => x.CountryID == countryId, cancellationToken);
        }

        public async Task<IReadOnlyList<CountryMaster>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.CountryMaster.AsNoTracking().OrderBy(x => x.CountryName).ToListAsync(cancellationToken);
        }

        public async Task AddAsync(CountryMaster country, CancellationToken cancellationToken = default)
        {
            await _context.CountryMaster.AddAsync(country, cancellationToken);
        }

        public void Update(CountryMaster country)
        {
            _context.CountryMaster.Update(country);
        }

        public void Delete(CountryMaster country)
        {
            _context.CountryMaster.Remove(country);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        #endregion CountryMaster
    }
}
