using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.Base;

namespace DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio
{
    public interface IRepositorioCompanhia : IRepositorioBase<Companhia>
    {
        Task<bool> VerificaNomeCompanhiaCriarAsync(string nomeCompanhia);
        
        Task<bool> VerificaNomeCompanhiaAtualizarAsync(Guid id, string nomeCompanhia);

        Task<Companhia?> ObterCompanhiaPorIdAsync(Guid id);

        Task<List<Companhia>> ListarCompanhiasAsync();
    }
}
