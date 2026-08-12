using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;

namespace DoCondadoAMordor.Dominio.Interfaces.IServico
{
    public interface IServicoToken
    {
        string GerarToken(Guardiao guardiao);
    }
}
