using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Obter
{
    public class ExpedicaoObterRequest(Guid id) : IRequest<ExpedicaoObterResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
