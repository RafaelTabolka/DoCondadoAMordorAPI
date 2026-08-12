using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Obter
{
    internal class GuardiaoObterHandler(IRepositorioGuardiao repositorioGuardiao) :
        IRequestHandler<GuardiaoObterRequest, GuardiaoObterResponse>
    {
        public async Task<GuardiaoObterResponse> Handle(
            GuardiaoObterRequest request, CancellationToken cancellationToken)
        {
            var validacao = new GuardiaoObterValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var guardiao = await repositorioGuardiao.ObterPorIdAsync(request.Id);

            if (guardiao == null)
                throw new Exception("Guardião não encontrado");

            var guardiaoResponse = new GuardiaoObterResponse(
                    guardiao.Id,
                    guardiao.NomeGuardiao
            );

            return guardiaoResponse;
        }
    }
}
