using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Listar
{
    internal class CompanhiaListarResponse(
            Guid id,
            string nomeCompanhia,
            string nomeLider,
            int tamanhoGrupo,
            string especialidade,
            string? observacoes,
            EnumSituacaoCompanhia situacaoCompanhia,
            EnumStatusCompanhia statusCompanhia,
            List<ExpedicaoDto> expedicoes
        )
    {
        public Guid Id { get; } = id;
        public string NomeCompanhia { get; } = nomeCompanhia;

        public string NomeLider { get; } = nomeLider;

        public int TamanhoGrupo { get; } = tamanhoGrupo;

        public string Especialidade { get; } = especialidade;

        public string? Observacoes { get; } = observacoes;

        public EnumSituacaoCompanhia SituacaoCompanhia { get; } = situacaoCompanhia;

        public EnumStatusCompanhia StatusCompanhia { get; } = statusCompanhia;

        public List<ExpedicaoDto> Expedicoes { get; } = expedicoes;
    }

    public class ExpedicaoDto(
            Guid id,
            string nomeExpedicao,
            EnumRegiaoExpedicao regiaoOrigemExpedicao,
            EnumRegiaoExpedicao regiaoDestinoExpedicao,
            string objetivoMissao,
            EnumNivelRiscoExpedicao nivelRiscoExpedicao,
            EnumStatusExpedicao statusExpedicao,
            DateTime dataPartida,
            string? observacoes
        )
    {
        public Guid Id { get; set; } = id;
        public string NomeExpedicao { get; set; } = nomeExpedicao;
        public EnumRegiaoExpedicao RegiaoOrigemExpedicao { get; set; } = regiaoOrigemExpedicao;
        public EnumRegiaoExpedicao RegiaoDestinoExpedicao { get; set; } = regiaoDestinoExpedicao;
        public string ObjetivoMissao { get; set; } = objetivoMissao;
        public EnumNivelRiscoExpedicao NivelRiscoExpedicao { get; set; } = nivelRiscoExpedicao;
        public EnumStatusExpedicao StatusExpedicao { get; set; } = statusExpedicao;
        public DateTime DataPartida { get; set; } = dataPartida;
        public string? Observacoes { get; set; } = observacoes;
    }
}
