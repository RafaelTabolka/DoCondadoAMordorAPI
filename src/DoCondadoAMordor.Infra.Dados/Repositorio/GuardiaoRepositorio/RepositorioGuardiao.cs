using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using DoCondadoAMordor.Infra.Dados.Contexto;
using DoCondadoAMordor.Infra.Dados.Repositorio.Base;
using Microsoft.EntityFrameworkCore;

namespace DoCondadoAMordor.Infra.Dados.Repositorio.GuardiaoRepositorio
{
    public class RepositorioGuardiao(DoCondadoAMordorContexto contexto) :
        RepositorioBase<Guardiao>(contexto), IRepositorioGuardiao
    {
        public async Task<bool> ExisteNomeAsync(string nome)
        {
            return await DbSet.AnyAsync(guardiao => guardiao.NomeGuardiao == nome);
        }

        public async Task<Guardiao?> ObterGuardiaoPorNomeAsync(string nome)
        {
            return await DbSet.FirstOrDefaultAsync(
                guardiao => guardiao.NomeGuardiao == nome
            );
        }
    }
}
