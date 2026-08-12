using DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoCondadoAMordor.Infra.Dados.Configuracoes
{
    internal class ExpedicaoConfiguracao : IEntityTypeConfiguration<Expedicao>
    {
        public void Configure(EntityTypeBuilder<Expedicao> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.NomeExpedicao)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.RegiaoOrigem)
                .IsRequired()
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(p => p.RegiaoDestino)
                .IsRequired()
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(p => p.ObjetivoMissao)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Observacoes)
                .IsRequired(false)
                .HasMaxLength(300);

            builder.Property(p => p.NivelRiscoExpedicao)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.Property(p => p.StatusExpedicao)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.Property(p => p.DataPartida)
                .IsRequired();

            builder.HasOne(p => p.Companhia)
                .WithMany(p => p.Expedicoes)
                .HasForeignKey(p => p.CompanhiaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("TB_Expedicoes");
        }
    }
}
