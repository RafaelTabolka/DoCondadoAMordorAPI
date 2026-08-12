using DoCondadoAMordor.Dominio.Entidades.CompanhiaEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Criar
{
    internal class CompanhiaCriarHandler(IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<CompanhiaCriarRequest, CompanhiaCriarResponse>
    {
        public async Task<CompanhiaCriarResponse> Handle(
            CompanhiaCriarRequest request, CancellationToken cancellationToken)
        {

            var validacao = new CompanhiaCriarValidation();

            var validacaoResultado = validacao.Validate(request);

            if (!validacaoResultado.IsValid)
                throw new ValidationException(validacaoResultado.Errors);

            var temRepeticaoNome = await repositorioCompanhia
                .VerificaNomeCompanhiaCriarAsync(request.NomeCompanhia);

            if (temRepeticaoNome)
            {
                throw new Exception("Nome da companhia já existente. Não é permitido repetição");
            }

            var companhia = new Companhia(
                    request.NomeCompanhia,
                    request.NomeLider,
                    request.TamanhoGrupo,
                    request.Especialidade,
                    request.Observacoes,
                    request.SituacaoCompanhia
            );

            await repositorioCompanhia.AdicionarAsync(companhia);

            await repositorioCompanhia.CommitAsync();

            return new CompanhiaCriarResponse(companhia.Id, "Companhia registrada com sucesso");
        }
    }
}