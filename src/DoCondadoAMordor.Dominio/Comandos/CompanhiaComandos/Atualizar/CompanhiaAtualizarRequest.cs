using DoCondadoAMordor.Dominio.Enumeradores;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Atualizar
{
    public class CompanhiaAtualizarRequest : IRequest<CompanhiaAtualizarResponse>
    {
        public Guid Id { get; set; }

        public string NomeCompanhia { get; set; } = string.Empty;

        public string NomeLider { get; set; } = string.Empty;

        public int TamanhoGrupo { get; set; }

        public string Especialidade { get; set; } = string.Empty;

        public string? Observacoes { get; set; }

        public EnumSituacaoCompanhia SituacaoCompanhia { get; set; }
    }
}
