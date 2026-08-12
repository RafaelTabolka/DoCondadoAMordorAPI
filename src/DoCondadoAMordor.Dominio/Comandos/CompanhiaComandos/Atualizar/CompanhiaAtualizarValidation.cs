using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Atualizar
{
    internal class CompanhiaAtualizarValidation : AbstractValidator<CompanhiaAtualizarRequest>
    {
        public CompanhiaAtualizarValidation()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("Id da companhia não pode ser vazio");

            RuleFor(c => c.NomeCompanhia)
                .NotEmpty().WithMessage("Nome da companhia não pode ser vazio")
                .MaximumLength(100).WithMessage("Nome da companhia deve ter no máximo 100 caracteres");

            RuleFor(c => c.NomeLider)
                .NotEmpty().WithMessage("Nome do líder não pode ser vazio")
                .MaximumLength(50).WithMessage("Nome do líder deve ter no máximo 50 caracteres");

            RuleFor(c => c.TamanhoGrupo)
                .GreaterThan(0).WithMessage("Tamanho do grupo deve ser maior que zero");

            RuleFor(c => c.Especialidade)
                .NotEmpty().WithMessage("Especialidade não pode ser vazio")
                .MaximumLength(100).WithMessage("Especialidade deve ter no máximo 100 caracteres");

            RuleFor(c => c.Observacoes)
                .MaximumLength(300).WithMessage("Observações deve ter no máximo 300 caracteres");

            RuleFor(c => c.SituacaoCompanhia)
                .IsInEnum().WithMessage("Situação da companhia inválida");
        }
    }
}
