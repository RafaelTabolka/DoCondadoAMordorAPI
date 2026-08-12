using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Atualizar
{
    internal class ExpedicaoAtualizarHandler(IRepositorioExpedicao repositorioExpedicao) :
        IRequestHandler<ExpedicaoAtualizarRequest, ExpedicaoAtualizarResponse>
    {
        public async Task<ExpedicaoAtualizarResponse> Handle(
            ExpedicaoAtualizarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new ExpedicaoAtualizarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var expedicao = await repositorioExpedicao.ObterPorIdAsync(request.Id);

            if (expedicao == null)
                return new ExpedicaoAtualizarResponse("Expedição não encontrada");

            expedicao.Atualizar(
                    request.NomeExpedicao,
                    request.RegiaoOrigem,
                    request.RegiaoDestino,
                    request.ObjetivoMissao,
                    request.Observacoes,
                    request.NivelRiscoExpedicao,
                    request.StatusExpedicao,
                    request.DataPartida,
                    request.CompanhiaId
            );

            repositorioExpedicao.Atualizar(expedicao);
            await repositorioExpedicao.CommitAsync();

            return new ExpedicaoAtualizarResponse("Expedição atualizada com sucesso");
        }
    }
}
