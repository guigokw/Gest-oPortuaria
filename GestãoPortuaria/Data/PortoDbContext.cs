using GestãoPortuaria.Models;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Data
{
    public class PortoDbContext : DbContext
    {

        public DbSet<GestãoPortuaria.Models.Empresa> Empresa { get; set; } = default!;

        public DbSet<GestãoPortuaria.Models.Funcionario> Funcionario { get; set; } = default!;

        public PortoDbContext(DbContextOptions<PortoDbContext> options) : base(options)
        {
        }
        public DbSet<GestãoPortuaria.Models.Embarcacao> Embarcacao { get; set; } = default!;

        public DbSet<GestãoPortuaria.Models.Berco> Berco { get; set; } = default!;

        public DbSet<GestãoPortuaria.Models.Atracacao> Atracacao { get; set; } = default!;

        public DbSet<GestãoPortuaria.Models.OperacaoPortuaria> OperacaoPortuaria { get; set; } = default!;

        

        public DbSet<GestãoPortuaria.Models.Carga> Carga { get; set; } = default!;
        public object Empresas { get; internal set; }
    }
}
