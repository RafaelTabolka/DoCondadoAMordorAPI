using DoCondadoAMordor.Dominio.Enumeradores;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Criar
{
    public class CompanhiaCriarRequest : IRequest<CompanhiaCriarResponse>
    {
        public string NomeCompanhia { get; set; } = string.Empty;

        public string NomeLider { get; set; } = string.Empty;

        public int TamanhoGrupo { get; set; }

        public string Especialidade { get; set; } = string.Empty;

        public string? Observacoes { get; set; }

        public EnumSituacaoCompanhia SituacaoCompanhia { get; set; }

        //não há necessidade. Status deve iniciar como ativo
        //public EnumStatusCompanhia StatusCompanhia { get; set; }
    }
}
