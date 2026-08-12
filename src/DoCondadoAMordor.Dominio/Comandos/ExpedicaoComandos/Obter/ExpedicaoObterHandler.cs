using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Obter
{
    internal class ExpedicaoObterHandler(IRepositorioExpedicao repositorioExpedicao) :
        IRequestHandler<ExpedicaoObterRequest, ExpedicaoObterResponse>
    {
        public async Task<ExpedicaoObterResponse> Handle(
            ExpedicaoObterRequest request, CancellationToken cancellationToken)
        {
            var expedicao = await repositorioExpedicao.ObterPorIdAsync(request.Id);

            if (expedicao == null)
                throw new Exception("Expedição não encontrada");

            var expedicaoResponse = new ExpedicaoObterResponse(
                    expedicao.Id,
                    expedicao.NomeExpedicao,
                    expedicao.RegiaoOrigem,
                    expedicao.RegiaoDestino,
                    expedicao.ObjetivoMissao,
                    expedicao.NivelRiscoExpedicao,
                    expedicao.StatusExpedicao,
                    expedicao.DataPartida,
                    expedicao.Observacoes,
                    expedicao.CompanhiaId
            );

            return expedicaoResponse;
        }
    }
}
