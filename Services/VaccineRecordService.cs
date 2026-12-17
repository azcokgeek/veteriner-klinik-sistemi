using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Services;

public class VaccineRecordService : IVaccineRecordService
{
    private readonly ApplicationDbContext _context;

    public VaccineRecordService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VaccineRecord>> GetByPetIdAsync(int petId)
    {
        return await _context.VaccineRecords
            .Include(v => v.Pet)
            .Where(v => v.PetId == petId)
            .OrderByDescending(v => v.ApplicationDate)
            .ToListAsync();
    }

    public async Task<VaccineRecord?> GetByIdAsync(int id)
    {
        return await _context.VaccineRecords
            .Include(v => v.Pet)
            .ThenInclude(p => p.Owner)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<VaccineRecord> CreateAsync(VaccineRecord record)
    {
        _context.VaccineRecords.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task<bool> UpdateAsync(int id, VaccineRecord updatedRecord)
    {
        var record = await _context.VaccineRecords.FindAsync(id);
        if (record == null) return false;

        record.VaccineName = updatedRecord.VaccineName;
        record.ApplicationDate = updatedRecord.ApplicationDate;
        record.NextDoseDate = updatedRecord.NextDoseDate;
        record.Notes = updatedRecord.Notes;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var record = await _context.VaccineRecords.FindAsync(id);
        if (record == null) return false;

        _context.VaccineRecords.Remove(record);
        await _context.SaveChangesAsync();
        return true;
    }
}
