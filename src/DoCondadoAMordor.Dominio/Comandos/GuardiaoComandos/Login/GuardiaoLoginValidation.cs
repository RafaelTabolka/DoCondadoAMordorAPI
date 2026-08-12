using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Login
{
    internal class GuardiaoLoginValidation : AbstractValidator<GuardiaoLoginRequest>
    {
        public GuardiaoLoginValidation()
        {
            RuleFor(g => g.Nome)
                .NotEmpty().WithMessage("Nome do guardião não pode ser vazio");

            RuleFor(g => g.Senha)
                .NotEmpty().WithMessage("Senha do guardião não pode ser vazio");
        }
    }
}
