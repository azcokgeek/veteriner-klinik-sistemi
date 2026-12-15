
using veteriner_klinik_sistemi.Models.Entities;

namespace veteriner_klinik_sistemi.Services.Interfaces;

public interface IPetService
{
    Task<List<Pet>> GetAllAsync(string? ownerId = null);

    Task<Pet?> GetByIdAsync(int id);

    Task<Pet> CreateAsync(Pet pet);

    Task<bool> UpdateAsync(int id, Pet updatedPet);

    Task<bool> DeleteAsync(int id);
}
