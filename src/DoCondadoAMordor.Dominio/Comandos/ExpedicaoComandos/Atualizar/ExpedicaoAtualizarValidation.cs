using FluentValidation;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Atualizar
{
    internal class ExpedicaoAtualizarValidation : AbstractValidator<ExpedicaoAtualizarRequest>
    {
        public ExpedicaoAtualizarValidation()
        {
            RuleFor(e => e.Id)
                .NotEmpty().WithMessage("Id da expedição não pode ser vazio");

            RuleFor(e => e.NomeExpedicao)
                .NotEmpty().WithMessage("Nome da expedição não pode ser vazio")
                .MaximumLength(100).WithMessage("Nome da expedição deve possuir no máximo 100 caracteres");

            RuleFor(e => e.RegiaoOrigem)
                .NotEmpty().WithMessage("Região de origem não pode ser vazio")
                .IsInEnum().WithMessage("Região incorreta");

            RuleFor(e => e.RegiaoDestino)
                .NotEmpty().WithMessage("Região de destino não pode ser vazia")
                .IsInEnum().WithMessage("Região incorreta");

            RuleFor(e => e.RegiaoOrigem)
                .NotEqual(e => e.RegiaoDestino)
                .WithMessage("Região de origem não pode ser igual a região de destino");

            RuleFor(e => e.ObjetivoMissao)
                .NotEmpty().WithMessage("Objetivo da missão não pode ser vazio")
                .MaximumLength(200).WithMessage("Objetivo da missão deve possuir no máximo 200 caracteres");

            RuleFor(e => e.Observacoes)
                .MaximumLength(300).WithMessage("Observações deve possuir no máximo 300 caracteres");

            RuleFor(e => e.NivelRiscoExpedicao)
                .NotEmpty().WithMessage("Nível de risco não pode ser vazio")
                .IsInEnum().WithMessage("Nível de risco da expedição incorreto");

            RuleFor(e => e.StatusExpedicao)
                .NotEmpty().WithMessage("Status da expedição não pode ser vazio")
                .IsInEnum().WithMessage("Status da expedição incorreto");

            RuleFor(e => e.DataPartida)
                .NotEmpty().WithMessage("Data de partida não pode ser vazia");

            RuleFor(e => e.CompanhiaId)
                .NotEmpty().WithMessage("Id da companhia não pode ser vazio");
        }
    }
}
