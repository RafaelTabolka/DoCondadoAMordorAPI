using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Obter
{
    internal class GuardiaoObterValidation : AbstractValidator<GuardiaoObterRequest>
    {
        public GuardiaoObterValidation()
        {
            RuleFor(g => g.Id)
                .NotEmpty().WithMessage("Id do guardião não pode ser vazio");
        }
    }
}
