using DoCondadoAMordor.Dominio.Enumeradores;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Ativar
{
    public class CompanhiaAtivarRequest(Guid id) : IRequest<CompanhiaAtivarResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
