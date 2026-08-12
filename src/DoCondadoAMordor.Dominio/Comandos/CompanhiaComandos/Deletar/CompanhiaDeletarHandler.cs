using DoCondadoAMordor.Dominio.Enumeradores;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Deletar
{
    internal class CompanhiaDeletarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaDeletarRequest, CompanhiaDeletarResponse>
    {
        public async Task<CompanhiaDeletarResponse> Handle(
            CompanhiaDeletarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new CompanhiaDeletarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var companhia = await repositorioCompanhia.ObterCompanhiaPorIdAsync(request.Id);

            if (companhia == null)
                return new CompanhiaDeletarResponse("Companhia não encontrada");

            if (companhia.StatusCompanhia == EnumStatusCompanhia.Inativo && companhia.Expedicoes.Count > 0)
                return new CompanhiaDeletarResponse("Companhia já está inativa e possui expedições atreladas");

            if (companhia.Expedicoes.Count > 0)
            {
                companhia.Desativar();
                repositorioCompanhia.Atualizar(companhia);
                await repositorioCompanhia.CommitAsync();

                return new CompanhiaDeletarResponse(
                    "Por estar atrelada a uma ou mais expedições, a companhia foi desativada");
            }

            repositorioCompanhia.Deletar(companhia.Id);
            await repositorioCompanhia.CommitAsync();

            return new CompanhiaDeletarResponse("Companhia excluída com sucesso");
        }
    }
}
