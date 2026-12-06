using Education_Lms.Application.Common.Validation;
using Education_Lms.Application.DTOs.Master;
using Education_Lms.Application.Interfaces.Repositories.Master;
using Education_Lms.Application.Interfaces.Services;
using Education_Lms.Domain.Entities.Master;

namespace Education_Lms.Application.Services.Master;

public class CountryMasterService : ICountryMasterService
{
    private readonly ICountryMasterRepository _repository;

    public CountryMasterService(ICountryMasterRepository repository)
    {
        _repository = repository;
    }

    public async Task<CountryMasterResponse> InsertUpdateAsync(CountryMasterRequest request, CancellationToken cancellationToken = default)
    {

        ValidateRequest(request);

        var countryCode = request.CountryCode!.Trim().ToUpperInvariant();
        var countryName = request.CountryName!.Trim();

        CountryMaster country;

        if (request.CountryID == null || request.CountryID == Guid.Empty)
        {
            // 2. INSERT
            if (await _repository.ExistsByCountryCodeAsync(countryCode, cancellationToken))
                throw new FieldValidationException("Country code already exists.", "txtCountryCode");

            country = new CountryMaster
            {
                CountryID = Guid.NewGuid(),
                CountryCode = countryCode,
                CountryName = countryName,
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "Admin"
            };

            await _repository.AddAsync(country, cancellationToken);
        }
        else
        {
            // 3. UPDATE
            country = await _repository.GetByIdAsync(request.CountryID.Value, cancellationToken)
                      ?? throw new ArgumentException("Country not found.");

            if (!string.Equals(country.CountryCode, countryCode, StringComparison.OrdinalIgnoreCase) &&
                await _repository.ExistsByCountryCodeAsync(countryCode, cancellationToken))
            {
                throw new FieldValidationException("Country code already exists.", "txtCountryCode");
            }

            country.CountryCode = countryCode;
            country.CountryName = countryName;
            country.IsActive = request.IsActive;
            country.ModifiedDate = DateTime.UtcNow;
            country.ModifiedBy = "Admin";

            _repository.Update(country);
        }

        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(country);
    }

    public async Task<IReadOnlyList<CountryMasterResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var countries = await _repository.GetAllAsync(cancellationToken);
        return countries.Select(MapToResponse).ToList();
    }

    public async Task<CountryMasterResponse?> GetByIdAsync(Guid countryId, CancellationToken cancellationToken = default)
    {
        var country = await _repository.GetByIdAsync(countryId, cancellationToken);
        return country == null ? null : MapToResponse(country);
    }

    public async Task<bool> DeleteAsync(Guid countryId, CancellationToken cancellationToken = default)
    {
        var country = await _repository.GetByIdAsync(countryId, cancellationToken);

        if (country == null)
            return false;

        _repository.Delete(country);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    // ---------- private helpers ----------
    private static void ValidateRequest(CountryMasterRequest request)
    {
        if (request == null)
            throw new ArgumentException("Request cannot be null.");

        FieldValidator.Check(request.CountryCode, "country code", "txtCountryCode", FieldType.Enter, 10);
        FieldValidator.Check(request.CountryName, "country name", "txtCountryName", FieldType.Enter, 100);
    }

    private static CountryMasterResponse MapToResponse(CountryMaster country)
    {
        return new CountryMasterResponse
        {
            CountryID = country.CountryID,
            CountryCode = country.CountryCode,
            CountryName = country.CountryName,
            IsActive = country.IsActive,
            CreatedDate = country.CreatedDate,
            CreatedBy = country.CreatedBy
        };
    }
}