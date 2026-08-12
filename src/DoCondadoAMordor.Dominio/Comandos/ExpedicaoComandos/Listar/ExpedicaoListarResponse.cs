using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Listar
{
    internal class ExpedicaoListarResponse(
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
        public Guid Id { get; set; } = id;
        public string NomeExpedicao { get; set; } = nomeExpedicao;
        public EnumRegiaoExpedicao RegiaoOrigem { get; set; } = regiaoOrigem;
        public EnumRegiaoExpedicao RegiaoDestino { get; set; } = regiaoDestino;
        public string ObjetivoMissao { get; set; } = objetivoMissao;
        public EnumNivelRiscoExpedicao NivelRiscoExpedicao { get; set; } = nivelRiscoExpedicao;
        public EnumStatusExpedicao StatusExpedicao { get; set; } = statusExpedicao;
        public DateTime DataPartida { get; set; } = dataPartida;
        public string? Observacoes { get; set; } = observacoes;
        public Guid CompanhiaId { get; set; } = companhiaId;
    }
}
