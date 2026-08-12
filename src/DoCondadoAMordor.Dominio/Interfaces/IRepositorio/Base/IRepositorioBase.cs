using DoCondadoAMordor.Dominio.Entidades.Base;

namespace DoCondadoAMordor.Dominio.Interfaces.IRepositorio.Base
{
    public interface IRepositorioBase<TEntity> where TEntity : EntidadeBase
    {
        Task<TEntity?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<TEntity>> ObterTodosAsync();
        Task AdicionarAsync(TEntity entidade);
        void Atualizar(TEntity entidade);
        void Deletar(Guid id);
        Task CommitAsync();
    }
}
