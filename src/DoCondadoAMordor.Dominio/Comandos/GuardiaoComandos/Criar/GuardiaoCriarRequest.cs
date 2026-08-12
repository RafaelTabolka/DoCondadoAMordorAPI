using MediatR;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Criar
{
    public class GuardiaoCriarRequest : IRequest<GuardiaoCriarResponse>
    {
        public string Nome { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        public string ConfirmaSenha { get; set; } = string.Empty;
    }
}
