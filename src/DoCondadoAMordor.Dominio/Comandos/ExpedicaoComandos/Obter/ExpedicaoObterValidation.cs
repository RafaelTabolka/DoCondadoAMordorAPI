using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Obter
{
    internal class ExpedicaoObterValidation : AbstractValidator<ExpedicaoObterRequest>
    {
        public ExpedicaoObterValidation()
        {
            RuleFor(e => e.Id)
                .NotEmpty().WithMessage("Id da expedição não pode ser vazio");
        }
    }
}
