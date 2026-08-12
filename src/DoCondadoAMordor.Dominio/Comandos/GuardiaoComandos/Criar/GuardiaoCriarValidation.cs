using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Criar
{
    internal class GuardiaoCriarValidation : AbstractValidator<GuardiaoCriarRequest>
    {
        public GuardiaoCriarValidation()
        {
            RuleFor(g => g.Nome)
                .NotEmpty().WithMessage("Nome do guardião não pode ser vazio")
                .MaximumLength(50).WithMessage("Nome do guardião deve ter no máximo 50 caracteres");

            RuleFor(g => g.Senha)
                .NotEmpty().WithMessage("Senha não pode ser vazia")
                .Matches(@"(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}")
                .WithMessage("A senha deve ter uma letra minúscula, " +
                    "uma maiúscula, um dígito, um caractere especial e no mínimo 8 caracteres")
                .Equal(g => g.ConfirmaSenha)
                .WithMessage("As duas senhas precisam ser iguais");
        }
    }
}
