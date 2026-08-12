using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Listar
{
    public class GuardiaoListarRequest : IRequest<List<GuardiaoListarResponse>>;
}
