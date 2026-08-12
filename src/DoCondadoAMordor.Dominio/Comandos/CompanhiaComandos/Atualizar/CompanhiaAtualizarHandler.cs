using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Atualizar
{
    internal class CompanhiaAtualizarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaAtualizarRequest, CompanhiaAtualizarResponse>
    {
        public async Task<CompanhiaAtualizarResponse> Handle(
            CompanhiaAtualizarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new CompanhiaAtualizarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var companhia = await repositorioCompanhia.ObterPorIdAsync(request.Id);

            if (companhia == null)
                return new CompanhiaAtualizarResponse("Companhia não encontrada");

            var existeNomeCompanhia = await repositorioCompanhia
                .VerificaNomeCompanhiaAtualizarAsync(request.Id, request.NomeCompanhia);

            if (existeNomeCompanhia)
                return new CompanhiaAtualizarResponse("Nome da companhia ja em uso");

            companhia.Atualizar(
                    request.NomeCompanhia,
                    request.NomeLider,
                    request.TamanhoGrupo,
                    request.Especialidade,
                    request.Observacoes,
                    request.SituacaoCompanhia
            );

            repositorioCompanhia.Atualizar(companhia);
            await repositorioCompanhia.CommitAsync();

            return new CompanhiaAtualizarResponse("Companhia atualizada com sucesso");
        }
    }
}
