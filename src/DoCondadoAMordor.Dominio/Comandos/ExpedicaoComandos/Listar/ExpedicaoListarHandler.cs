using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Listar
{
    internal class ExpedicaoListarHandler(IRepositorioExpedicao repositorioExpedicao) :
        IRequestHandler<ExpedicaoListarRequest, List<ExpedicaoListarResponse>>
    {
        public async Task<List<ExpedicaoListarResponse>> Handle(
            ExpedicaoListarRequest request, CancellationToken cancellationToken)
        {
            var expedicoes = await repositorioExpedicao.ObterTodosAsync();

            var expedicoesReponse = expedicoes.Select(e => new ExpedicaoListarResponse(
                    e.Id,
                    e.NomeExpedicao,
                    e.RegiaoOrigem,
                    e.RegiaoDestino,
                    e.ObjetivoMissao,
                    e.NivelRiscoExpedicao,
                    e.StatusExpedicao,
                    e.DataPartida,
                    e.Observacoes,
                    e.CompanhiaId
            )).ToList();

            return expedicoesReponse;
        }
    }
}
