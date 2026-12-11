using Microsoft.AspNetCore.Identity;
using veteriner_klinik_sistemi.Models.Entities;

namespace veteriner_klinik_sistemi.Models.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}