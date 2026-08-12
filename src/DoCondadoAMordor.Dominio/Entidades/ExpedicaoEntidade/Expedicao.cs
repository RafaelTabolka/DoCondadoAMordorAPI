using DoCondadoAMordor.Dominio.Entidades.Base;
using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade
{
    public class Expedicao : EntidadeBase
    {
        public string NomeExpedicao { get; private set; } = string.Empty;

        public EnumRegiaoExpedicao RegiaoOrigem { get; private set; }

        public EnumRegiaoExpedicao RegiaoDestino { get; private set; }

        public string ObjetivoMissao { get; private set; } = string.Empty;

        public string? Observacoes { get; private set; }
        
        public EnumNivelRiscoExpedicao NivelRiscoExpedicao { get; private set; }

        public EnumStatusExpedicao StatusExpedicao { get; private set; }

        public DateTime DataPartida { get; private set; }

        public Guid CompanhiaId { get; private set; }

        public Companhia Companhia { get; private set; } = null!;

        public Expedicao (
            string nomeExpedicao,
            EnumRegiaoExpedicao regiaoOrigem,
            EnumRegiaoExpedicao regiaoDestino,
            string objetivoMissao,
            string? observacoes,
            EnumNivelRiscoExpedicao nivelRiscoExpedicao,
            EnumStatusExpedicao statusExpedicao,
            DateTime dataPartida,
            Guid companhiaId
            )
        {
            Id = Guid.NewGuid();
            NomeExpedicao = nomeExpedicao;
            RegiaoOrigem = regiaoOrigem;
            RegiaoDestino = regiaoDestino;
            ObjetivoMissao = objetivoMissao;
            Observacoes = observacoes;
            NivelRiscoExpedicao = nivelRiscoExpedicao;
            StatusExpedicao = statusExpedicao;
            DataPartida = dataPartida;
            CompanhiaId = companhiaId;
        }

        public void Atualizar(
            string nomeExpedicao,
            EnumRegiaoExpedicao regiaoOrigem,
            EnumRegiaoExpedicao regiaoDestino,
            string objetivoMissao,
            string? observacoes,
            EnumNivelRiscoExpedicao nivelRiscoExpedicao,
            EnumStatusExpedicao statusExpedicao,
            DateTime dataPartida,
            Guid companhiaId
            )
        {
            NomeExpedicao = nomeExpedicao;
            RegiaoOrigem = regiaoOrigem;
            RegiaoDestino = regiaoDestino;
            ObjetivoMissao = objetivoMissao;
            Observacoes = observacoes;
            NivelRiscoExpedicao = nivelRiscoExpedicao;
            StatusExpedicao = statusExpedicao;
            DataPartida = dataPartida;
            CompanhiaId = companhiaId;
        }
    }
}
