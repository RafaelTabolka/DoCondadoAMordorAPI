using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Listar
{
    internal class GuardiaoListarHandler(IRepositorioGuardiao repositorioGuardiao) :
        IRequestHandler<GuardiaoListarRequest, List<GuardiaoListarResponse>>
    {
        public async Task<List<GuardiaoListarResponse>> Handle(
            GuardiaoListarRequest request, CancellationToken cancellationToken)
        {
            var guardioes = await repositorioGuardiao.ObterTodosAsync();

            var guardioesResponse = guardioes.Select(g => new GuardiaoListarResponse(
                    g.Id,
                    g.NomeGuardiao
            )).ToList();

            return guardioesResponse;
        }
    }
}
