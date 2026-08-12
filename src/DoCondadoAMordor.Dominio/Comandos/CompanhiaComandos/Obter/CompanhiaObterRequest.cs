using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Obter
{
    public class CompanhiaObterRequest(Guid id) : IRequest<CompanhiaObterResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
