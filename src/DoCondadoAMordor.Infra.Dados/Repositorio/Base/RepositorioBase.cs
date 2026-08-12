using DoCondadoAMordor.Dominio.Entidades.Base;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.Base;
using DoCondadoAMordor.Infra.Dados.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DoCondadoAMordor.Infra.Dados.Repositorio.Base
{
    public class RepositorioBase<TEntity>(DoCondadoAMordorContexto contexto) :
        IRepositorioBase<TEntity> where TEntity : EntidadeBase
    {

        protected readonly DbSet<TEntity> DbSet = contexto.Set<TEntity>();

        public async Task AdicionarAsync(TEntity entidade)
        {
            await DbSet.AddAsync(entidade);
        }

        public void Atualizar(TEntity entidade)
        {
            DbSet.Update(entidade);
        }

        public void Deletar(Guid id)
        {
            var entidade = DbSet.Find(id);

            if (entidade is not null)
                DbSet.Remove(entidade);
        }

        public async Task<TEntity?> ObterPorIdAsync(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>> ObterTodosAsync()
        {
            return await DbSet.ToListAsync();
        }

        public async Task CommitAsync()
        {
            await contexto.SaveChangesAsync();
        }
    }
}
