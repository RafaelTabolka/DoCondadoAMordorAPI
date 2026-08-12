using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Obter
{
    public class GuardiaoObterRequest(Guid id) : IRequest<GuardiaoObterResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
