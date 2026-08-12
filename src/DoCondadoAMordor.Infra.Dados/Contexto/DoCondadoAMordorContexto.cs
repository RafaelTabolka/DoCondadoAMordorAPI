using DoCondadoAMordor.Dominio.Entidades.Base;
using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade;
using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Infra.CrossCutting.Extensoes;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace DoCondadoAMordor.Infra.Dados.Contexto
{
    public class DoCondadoAMordorContexto(DbContextOptions<DoCondadoAMordorContexto> opcoes) : DbContext(opcoes)
    {
        public DbSet<Companhia> CompanhiaSet { get; set; }
        public DbSet<Expedicao> ExpedicaoSet { get; set; }
        public DbSet<Guardiao> GuardiaoSet { get; set; }

        // Aplica automaticamente as configurações das entidades ao criar o modelo do banco.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); 

            base.OnModelCreating(modelBuilder);
        }

        // Preenche automaticamente as datas de criação e edição antes de salvar as alterações no banco.
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            DefinirInformacoesDeCriacao();
            DefinirInformacoesDeAtualizacao();
            return base.SaveChangesAsync(cancellationToken);
        }

        // Retorna as entidades rastreadas pelo Entity Framework que possuem o tipo e o estado informados.
        private IEnumerable<TEntityBase> ObterEntidadesRastreadasPorEstado<TEntityBase>(
            EntityState estadoEntidade)
        {
            // Esse trecho procura, entre todas as entidades rastreadas pelo Entity Framework,
            // aquelas que possuem o tipo e o estado solicitados.

            /*
            ChangeTracker.Entries()
            Retorna todos os registros que o Entity Framework está rastreando naquele momento.
            Cada registro contém principalmente:
            e.Entity: a entidade propriamente dita;
            e.State: o estado da entidade, como Added, Modified ou Deleted.

            from e in ChangeTracker.Entries()
            Percorre cada registro rastreado. A letra "e" representa um registro por vez.
            "e" não é diretamente a entidade. Ele é um registro de rastreamento 
            que contém a entidade e seu estado.

            where e.Entity is TEntityBase
            Verifica se a entidade pertence ao tipo solicitado.
            Assim, somente entidades que herdam de EntidadeBase serão selecionadas.

            && e.State == estadoEntidade
            Verifica se a entidade possui o estado solicitado.
            Por exemplo, se foi informado: EntityState.Added

            select (TEntityBase)e.Entity;
            Seleciona a entidade encontrada e converte seu tipo para TEntityBase.
             */
            return from e in ChangeTracker.Entries()
                   where e.Entity is TEntityBase && e.State == estadoEntidade
                   select (TEntityBase)e.Entity;
        }

        // Define a data de criação das entidades que estão sendo adicionadas ao banco.
        protected virtual void DefinirInformacoesDeCriacao()
        {
            ObterEntidadesRastreadasPorEstado<EntidadeBase>(EntityState.Added)
                .ForEach(entidade => entidade.CriadoEm = DateTime.UtcNow);
        }

        // Define a data de edição das entidades que estão sendo alteradas no banco.
        protected virtual void DefinirInformacoesDeAtualizacao()
        {
            ObterEntidadesRastreadasPorEstado<EntidadeBase>(EntityState.Modified)
                .ForEach(entidade => entidade.EditadoEm = DateTime.UtcNow);
        }
    }
}
