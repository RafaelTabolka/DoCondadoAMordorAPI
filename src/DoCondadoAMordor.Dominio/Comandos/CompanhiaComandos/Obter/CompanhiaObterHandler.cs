using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Obter
{
    internal class CompanhiaObterHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaObterRequest, CompanhiaObterResponse>
    {
        public async Task<CompanhiaObterResponse> Handle(
            CompanhiaObterRequest request, CancellationToken cancellationToken)
        {
            var companhia = await repositorioCompanhia.ObterCompanhiaPorIdAsync(request.Id);

            if (companhia == null)
                throw new Exception("Companhia não encontrada");

            var companhiaResponse = new CompanhiaObterResponse(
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
                            expedicao.StatusExpedicao
                    )).ToList()
            );

            return companhiaResponse;
        }
    }
}
