using CitaFacil.Models;

namespace CitaFacil.Services;

public interface IBusinessSettingsService
{
    Task<BusinessSettings> GetAsync();

    Task UpdateAsync(string businessName, TimeOnly openTime, TimeOnly closeTime);
}