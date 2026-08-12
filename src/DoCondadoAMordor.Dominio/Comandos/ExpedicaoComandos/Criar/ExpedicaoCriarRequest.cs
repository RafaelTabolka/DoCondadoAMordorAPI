using DoCondadoAMordor.Dominio.Enumeradores;
using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Criar
{
    public class ExpedicaoCriarRequest : IRequest<ExpedicaoCriarResponse>
    {
        public string NomeExpedicao { get; set; } = string.Empty;
        public EnumRegiaoExpedicao RegiaoOrigem { get; set; }
        public EnumRegiaoExpedicao RegiaoDestino { get; set; }
        public string ObjetivoMissao { get; set; } = string.Empty;
        public EnumNivelRiscoExpedicao NivelRiscoExpedicao { get; set; }
        public EnumStatusExpedicao StatusExpedicao { get; set; }
        public DateTime DataPartida { get; set; }
        public string? Observacoes { get; set; } = string.Empty;
        public Guid CompanhiaId { get; set; }
    }
}
