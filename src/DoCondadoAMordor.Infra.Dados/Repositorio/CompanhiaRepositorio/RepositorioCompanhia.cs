using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using DoCondadoAMordor.Infra.Dados.Contexto;
using DoCondadoAMordor.Infra.Dados.Repositorio.Base;
using Microsoft.EntityFrameworkCore;

namespace DoCondadoAMordor.Infra.Dados.Repositorio.CompanhiaRepositorio
{
    public class RepositorioCompanhia(DoCondadoAMordorContexto contexto) :
        RepositorioBase<Companhia>(contexto), IRepositorioCompanhia
    {
        public async Task<bool> VerificaNomeCompanhiaAtualizarAsync(Guid id, string nomeCompanhia)
        {
            return await DbSet
                .AnyAsync(companhia => companhia.Id != id &&
                    companhia.NomeCompanhia == nomeCompanhia.Trim()
                );
        }

        public async Task<bool> VerificaNomeCompanhiaCriarAsync(string nomeCompanhia)
        {
            return await DbSet.AnyAsync(companhia => companhia.NomeCompanhia == nomeCompanhia);
        }

        public async Task<Companhia?> ObterCompanhiaPorIdAsync(Guid id)
        {
            return await DbSet
                .Include(companhia => companhia.Expedicoes)
                .FirstOrDefaultAsync(companhia => companhia.Id == id);
        }

        public async Task<List<Companhia>> ListarCompanhiasAsync()
        {
            return await DbSet
                .Include(companhia => companhia.Expedicoes)
                .ToListAsync();
        }
    }
}
