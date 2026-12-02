using CitaFacil.Data;
using CitaFacil.Models;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Services;

public class BusinessSettingsService : IBusinessSettingsService
{
    private readonly AppDbContext _context;

    public BusinessSettingsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BusinessSettings> GetAsync()
    {
        var settings = await _context.Settings
            .AsNoTracking()
            .FirstOrDefaultAsync();

        return settings ?? new BusinessSettings();
    }

    public async Task UpdateAsync(string businessName, TimeOnly openTime, TimeOnly closeTime)
    {
        var settings = await _context.Settings.FirstOrDefaultAsync();

        if (settings == null)
        {
            settings = new BusinessSettings();
            _context.Settings.Add(settings);
        }

        settings.BusinessName = businessName.Trim();
        settings.OpenTime = openTime;
        settings.CloseTime = closeTime;

        await _context.SaveChangesAsync();
    }
}