using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Data
{
    public class PortoDbContext : DbContext
    {
    public DbSet<GestãoPortuaria.Models.Embarcacao> Embarcacao { get; set; } = default!;
    }
}
