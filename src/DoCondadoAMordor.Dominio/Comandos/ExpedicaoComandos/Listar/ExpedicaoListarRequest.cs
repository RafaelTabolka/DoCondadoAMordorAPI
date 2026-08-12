using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Listar
{
    public class ExpedicaoListarRequest : IRequest<List<ExpedicaoListarResponse>>;
}
