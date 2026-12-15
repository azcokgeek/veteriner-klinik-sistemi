
using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Services;

public class PetService : IPetService
{
    private readonly ApplicationDbContext _context;

    public PetService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pet>> GetAllAsync(string? ownerId = null)
    {
        var query = _context.Pets
            .Include(p => p.Owner)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(ownerId))
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        return await query.ToListAsync();
    }

    public async Task<Pet?> GetByIdAsync(int id)
    {
        return await _context.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Pet> CreateAsync(Pet pet)
    {
        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        await _context.Entry(pet)
            .Reference(p => p.Owner)
            .LoadAsync();

        return pet;
    }

    public async Task<bool> UpdateAsync(int id, Pet updatedPet)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
            return false;

        pet.Name = updatedPet.Name;
        pet.Species = updatedPet.Species;
        pet.Breed = updatedPet.Breed;
        pet.BirthDate = updatedPet.BirthDate;
        pet.Gender = updatedPet.Gender;
        pet.Notes = updatedPet.Notes;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
            return false;

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();

        return true;
    }
}
