using veteriner_klinik_sistemi.Models.Entities;

namespace veteriner_klinik_sistemi.Services.Interfaces;

public interface IVaccineRecordService
{
    Task<List<VaccineRecord>> GetByPetIdAsync(int petId);
    Task<VaccineRecord?> GetByIdAsync(int id);
    Task<VaccineRecord> CreateAsync(VaccineRecord record);
    Task<bool> UpdateAsync(int id, VaccineRecord updatedRecord);
    Task<bool> DeleteAsync(int id);
}
