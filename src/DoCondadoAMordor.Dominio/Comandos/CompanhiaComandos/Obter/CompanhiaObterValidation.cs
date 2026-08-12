using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Obter
{
    internal class CompanhiaObterValidation : AbstractValidator<CompanhiaObterRequest>
    {
        public CompanhiaObterValidation()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("Id da companhia não pode ser vazio");
        }
    }
}
