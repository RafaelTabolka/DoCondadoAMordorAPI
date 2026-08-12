using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.Base;

namespace DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio
{
    public interface IRepositorioGuardiao : IRepositorioBase<Guardiao>
    {
        Task<bool> ExisteNomeAsync(string nome);
        Task<Guardiao?> ObterGuardiaoPorNomeAsync(string nome);
    }
}
