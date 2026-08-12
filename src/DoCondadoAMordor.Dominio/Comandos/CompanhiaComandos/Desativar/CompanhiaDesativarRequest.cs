using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Desativar
{
    public class CompanhiaDesativarRequest(Guid id) : IRequest<CompanhiaDesativarResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
