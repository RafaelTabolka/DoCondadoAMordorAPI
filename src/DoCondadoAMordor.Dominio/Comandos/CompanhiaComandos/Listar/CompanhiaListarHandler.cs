using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Listar
{
    internal class CompanhiaListarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaListarRequest, List<CompanhiaListarResponse>>
    {
        public async Task<List<CompanhiaListarResponse>> Handle(
            CompanhiaListarRequest request, CancellationToken cancellationToken)
        {

            var companhias = await repositorioCompanhia.ListarCompanhiasAsync();

            var companhiasResponse = companhias.Select(companhia => new CompanhiaListarResponse(
                companhia.Id,
                companhia.NomeCompanhia,
                companhia.NomeLider,
                companhia.TamanhoGrupo,
                companhia.Especialidade,
                companhia.Observacoes,
                companhia.SituacaoCompanhia,
                companhia.StatusCompanhia,
                companhia.Expedicoes
                .Select(expedicao => new ExpedicaoDto(
                        expedicao.Id,
                        expedicao.NomeExpedicao,
                        expedicao.RegiaoOrigem,
                        expedicao.RegiaoDestino,
                        expedicao.ObjetivoMissao,
                        expedicao.NivelRiscoExpedicao,
                        expedicao.StatusExpedicao,
                        expedicao.DataPartida,
                        expedicao.Observacoes
                    )).ToList()
            )).ToList();

            return companhiasResponse;
        }
    }
}