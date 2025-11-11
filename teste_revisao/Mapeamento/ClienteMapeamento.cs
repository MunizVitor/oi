using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using teste_revisao.Entidades;

namespace teste_revisao.Mapeamento
{
    public class ClienteMapeamento : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("CLIENTE");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("ID");

            builder.Property(x => x.IsAtivo).HasColumnName("IN_ATIVO").IsRequired();

            builder.Property(x => x.Nome)
                .HasColumnName("NM_CLIENTE")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CPF)
                .HasColumnName("NR_CPF")
                .HasMaxLength(11)
                .IsRequired();
        }
    }
}
