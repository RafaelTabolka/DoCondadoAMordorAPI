using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Listar
{
    public class CompanhiaListarRequest : IRequest<List<CompanhiaListarResponse>>;
}
