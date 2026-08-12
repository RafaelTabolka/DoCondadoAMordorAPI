using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Deletar
{
    internal class CompanhiaDeletarValidation : AbstractValidator<CompanhiaDeletarRequest>
    {
        public CompanhiaDeletarValidation()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("Id não pode ser vazio");
        }
    }
}
