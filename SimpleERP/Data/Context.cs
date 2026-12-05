using Microsoft.EntityFrameworkCore;
using SimpleERP.Models;

namespace SimpleERP.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        public DbSet<Usuario> Usuario { get; set; }

        public DbSet<Cliente> Cliente { get; set; } = default!;

        public DbSet<Fornecedor> Fornecedor { get; set; } = default!;

        public DbSet<Empresa> Empresa { get; set; } = default!;

        public DbSet<SimpleERP.Models.Produto> Produto { get; set; } = default!;

    }
}
