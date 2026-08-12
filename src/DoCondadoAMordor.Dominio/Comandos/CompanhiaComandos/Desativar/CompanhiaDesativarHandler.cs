using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Desativar
{
    internal class CompanhiaDesativarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaDesativarRequest, CompanhiaDesativarResponse>
    {
        public async Task<CompanhiaDesativarResponse> Handle(
            CompanhiaDesativarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new CompanhiaDesativarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var companhia = await repositorioCompanhia.ObterPorIdAsync(request.Id);

            if (companhia == null)
                return new CompanhiaDesativarResponse("Companhia não encontrada");

            companhia.Desativar();

            repositorioCompanhia.Atualizar(companhia);
            await repositorioCompanhia.CommitAsync();

            return new CompanhiaDesativarResponse("Companhia desativada com sucesso");
        }
    }
}
