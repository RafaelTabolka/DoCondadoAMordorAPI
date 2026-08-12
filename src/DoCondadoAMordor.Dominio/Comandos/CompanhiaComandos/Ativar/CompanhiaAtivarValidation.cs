using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Ativar
{
    internal class CompanhiaAtivarValidation : AbstractValidator<CompanhiaAtivarRequest>
    {
        public CompanhiaAtivarValidation()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("Id de atualização não pode ser vazio");
        }
    }
}
