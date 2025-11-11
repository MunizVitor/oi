using Microsoft.EntityFrameworkCore;
using teste_revisao.Entidades;
using teste_revisao.Mapeamento;

namespace teste_revisao.Contexto
{
    //Tem na prova
    public sealed class ContextoBancoDados : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }

        public ContextoBancoDados(DbContextOptions<ContextoBancoDados> options) : base(options)
        {
            if (Database.GetPendingMigrations().Any())
                Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //precisa saber implementar
            modelBuilder.ApplyConfiguration(new ClienteMapeamento());

        }
    }
}