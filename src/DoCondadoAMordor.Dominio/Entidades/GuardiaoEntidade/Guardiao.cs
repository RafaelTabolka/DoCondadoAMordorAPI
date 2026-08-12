using DoCondadoAMordor.Dominio.Entidades.Base;
using DoCondadoAMordor.Dominio.Enumeradores;

namespace DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade
{
    public class Guardiao : EntidadeBase
    {
        public string NomeGuardiao { get; private set; } = string.Empty;

        public string Senha { get; private set; } = string.Empty;

        public EnumPapelGuardiao Papel { get; private set; }

        public Guardiao (string nomeGuardiao)
        {
            Id = Guid.NewGuid();
            NomeGuardiao = nomeGuardiao.Trim();
            Papel = EnumPapelGuardiao.Comum;
        }

        public void DefineSenhaHash(string senhaHash)
        {
            Senha = senhaHash;
        }
    }
}
