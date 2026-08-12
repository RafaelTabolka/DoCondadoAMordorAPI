using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Deletar
{
    public class CompanhiaDeletarRequest(Guid id) : IRequest<CompanhiaDeletarResponse>
    {
        public Guid Id { get; set; } = id;
    }
}
