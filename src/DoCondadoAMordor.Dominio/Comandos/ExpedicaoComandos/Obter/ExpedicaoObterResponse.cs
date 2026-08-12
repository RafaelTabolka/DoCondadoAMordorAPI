using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Obter
{
    internal class ExpedicaoObterResponse(
            Guid id,
            string nomeExpedicao,
            EnumRegiaoExpedicao regiaoOrigem,
            EnumRegiaoExpedicao regiaoDestino,
            string objetivoMissao,
            EnumNivelRiscoExpedicao nivelRiscoExpedicao,
            EnumStatusExpedicao statusExpedicao,
            DateTime dataPartida,
            string? observacoes,
            Guid companhiaId
        )
    {
        public Guid Id { get; } = id;
        public string NomeExpedicao { get; } = nomeExpedicao;
        public EnumRegiaoExpedicao RegiaoOrigem { get; } = regiaoOrigem;
        public EnumRegiaoExpedicao RegiaoDestino { get; } = regiaoDestino;
        public string ObjetivoMissao { get; } = objetivoMissao;
        public EnumNivelRiscoExpedicao NivelRiscoExpedicao { get; } = nivelRiscoExpedicao;
        public EnumStatusExpedicao StatusExpedicao { get; } = statusExpedicao;
        public DateTime DataPartida { get; set; } = dataPartida;
        public string? Observacoes { get; } = observacoes;
        public Guid CompanhiaId { get; } = companhiaId;
    }
}
