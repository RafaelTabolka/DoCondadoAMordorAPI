using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Login
{
    public class GuardiaoLoginRequest : IRequest<GuardiaoLoginResponse>
    {
        public string Nome { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;
    }
}
