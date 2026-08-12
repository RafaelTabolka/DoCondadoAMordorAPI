using DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using DoCondadoAMordor.Infra.Dados.Contexto;
using DoCondadoAMordor.Infra.Dados.Repositorio.Base;

namespace DoCondadoAMordor.Infra.Dados.Repositorio.ExpedicaoRepositorio
{
    public class RepositorioExpedicao(DoCondadoAMordorContexto contexto) :
        RepositorioBase<Expedicao>(contexto), IRepositorioExpedicao;
}
