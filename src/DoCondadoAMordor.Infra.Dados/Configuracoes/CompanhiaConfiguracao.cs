using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoCondadoAMordor.Infra.Dados.Configuracoes
{
    internal class CompanhiaConfiguracao : IEntityTypeConfiguration<Companhia>
    {
        public void Configure(EntityTypeBuilder<Companhia> builder)
        {
            builder.HasKey(p => p.Id);

            // CI: ignora maiúsculas e minúsculas AI: ignora acentos
            builder.Property(p => p.NomeCompanhia)
                .IsRequired()
                .UseCollation("Latin1_General_CI_AI")
                .HasMaxLength(100);

            builder.HasIndex(i => i.NomeCompanhia)
                .IsUnique();

            builder.Property(p => p.NomeLider)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.TamanhoGrupo)
                .IsRequired();

            builder.Property(p => p.Especialidade)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Observacoes)
                .IsRequired(false)
                .HasMaxLength(300);

            builder.Property(p => p.SituacaoCompanhia)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.Property(p => p.StatusCompanhia)
                .IsRequired()
                .HasColumnType("varchar(10)");

            builder.ToTable("TB_Companhias");

        } 
    }
}
