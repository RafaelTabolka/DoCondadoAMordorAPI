using DoCondadoAMordor.Dominio.Entidades.ExpedicaoEntidade;
using DoCondadoAMordor.Dominio.Enumeradores;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using MediatR;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Criar
{
    internal class ExpedicaoCriarHandler(
        IRepositorioExpedicao repositorioExpedicao,
        IRepositorioCompanhia repositorioCompanhia) :
        IRequestHandler<ExpedicaoCriarRequest, ExpedicaoCriarResponse>
    {
        public async Task<ExpedicaoCriarResponse> Handle(
            ExpedicaoCriarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new ExpedicaoCriarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var companhia = await repositorioCompanhia.ObterPorIdAsync(request.CompanhiaId);

            if (companhia == null)
                throw new Exception("Companhia não encontrada");

            if (companhia.StatusCompanhia == EnumStatusCompanhia.Inativo)
                throw new Exception("Não pode ser atrelado uma expedição para uma companhia inativa");

            var expedicao = new Expedicao(
                    request.NomeExpedicao,
                    request.RegiaoOrigem,
                    request.RegiaoDestino,
                    request.ObjetivoMissao,
                    request.Observacoes,
                    request.NivelRiscoExpedicao,
                    request.StatusExpedicao,
                    request.DataPartida,
                    request.CompanhiaId
            );

            await repositorioExpedicao.AdicionarAsync(expedicao);
            await repositorioExpedicao.CommitAsync();

            return new ExpedicaoCriarResponse(expedicao.Id, "Expedição cadastrada com sucesso");
        }
    }
}
