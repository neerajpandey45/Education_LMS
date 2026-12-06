
using Education_Lms.Application.DTOs.Master;

namespace Education_Lms.Application.Interfaces.Services;
public interface ICountryMasterService
{
    Task<CountryMasterResponse> InsertUpdateAsync(CountryMasterRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CountryMasterResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CountryMasterResponse?> GetByIdAsync(Guid countryId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid countryId, CancellationToken cancellationToken = default);
}
