using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Ativar
{
    internal class CompanhiaAtivarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaAtivarRequest, CompanhiaAtivarResponse>
    {
        public async Task<CompanhiaAtivarResponse> Handle(
            CompanhiaAtivarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new CompanhiaAtivarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var companhia = await repositorioCompanhia.ObterPorIdAsync(request.Id);

            if (companhia == null)
            {
                return new CompanhiaAtivarResponse("Companhia não encontrada");
            }

            companhia.Ativar();

            repositorioCompanhia.Atualizar(companhia);
            await repositorioCompanhia.CommitAsync();

            return new CompanhiaAtivarResponse("Companhia ativada com sucesso");
        }
    }
}
