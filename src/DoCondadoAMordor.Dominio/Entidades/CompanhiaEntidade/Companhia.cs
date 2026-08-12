using DoCondadoAMordor.Dominio.Entidades.Base;
using DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade;
using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade
{
    public class Companhia : EntidadeBase
    {
        public string NomeCompanhia { get; private set; } = string.Empty;

        public string NomeLider { get; private set; } = string.Empty;

        public int TamanhoGrupo { get; private set; }

        public string Especialidade { get; private set; } = string.Empty;
        
        public string? Observacoes { get; private set; }

        public EnumSituacaoCompanhia SituacaoCompanhia { get; private set; }

        public EnumStatusCompanhia StatusCompanhia { get; private set; }

        public List<Expedicao> Expedicoes { get; set; } = new();

        public Companhia (
            string nomeCompanhia, 
            string nomeLider,
            int tamanhoGrupo,
            string especialidade,
            string? observacoes,
            EnumSituacaoCompanhia situacaoCompanhia
            )
        {
            Id = Guid.NewGuid();
            NomeCompanhia = nomeCompanhia.Trim();
            NomeLider = nomeLider;
            TamanhoGrupo = tamanhoGrupo;
            Especialidade = especialidade;
            Observacoes = observacoes;
            SituacaoCompanhia = situacaoCompanhia;
            StatusCompanhia = EnumStatusCompanhia.Ativo;
        }

        public void Atualizar(
            string nomeCompanhia,
            string nomeLider,
            int tamanhoGrupo,
            string especialidade,
            string? observacoes,
            EnumSituacaoCompanhia situacaoCompanhia
            )
        {
            NomeCompanhia = nomeCompanhia.ToLower();
            NomeLider = nomeLider;
            TamanhoGrupo = tamanhoGrupo;
            Especialidade = especialidade;
            Observacoes = observacoes;
            SituacaoCompanhia = situacaoCompanhia;
        }

        public void Ativar()
        {
            StatusCompanhia = EnumStatusCompanhia.Ativo;
        }

        public void Desativar()
        {
            StatusCompanhia = EnumStatusCompanhia.Inativo;
        }
    }
}
