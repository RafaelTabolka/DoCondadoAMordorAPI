using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoCondadoAMordor.Infra.Dados.Configuracoes
{
    internal class GuardiaoConfiguracao : IEntityTypeConfiguration<Guardiao>
    {
        public void Configure(EntityTypeBuilder<Guardiao> builder)
        {
            builder.HasKey(p => p.Id);

            // CI: ignora maiúsculas e minúsculas AI: ignora acentos
            builder.Property(p => p.NomeGuardiao)
                .IsRequired()
                .UseCollation("Latin1_General_CI_AI")
                .HasMaxLength(50);

            builder.HasIndex(p => p.NomeGuardiao)
                .IsUnique();

            builder.Property(p => p.Senha)
                .IsRequired();

            builder.Property(p => p.Papel)
                .IsRequired()
                .HasColumnType("varchar(20)");

            builder.ToTable("TB_Guardioes");
        }
    }
}
