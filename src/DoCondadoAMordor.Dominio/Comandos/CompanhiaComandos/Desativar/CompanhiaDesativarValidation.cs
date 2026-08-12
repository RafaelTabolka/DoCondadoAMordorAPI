using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Desativar
{
    internal class CompanhiaDesativarValidation : AbstractValidator<CompanhiaDesativarRequest>
    {
        public CompanhiaDesativarValidation()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("Id da companhia não pode ser vazio");
        }
    }
}
