using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IServico;
using MediatR;
using Microsoft.AspNetCore.Identity;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Criar
{
    internal class GuardiaoCriarHandler(
        IRepositorioGuardiao repositorioGuardiao,
        IPasswordHasher<Guardiao> senhaHasher,
        IServicoToken servicoToken) :
        IRequestHandler<GuardiaoCriarRequest, GuardiaoCriarResponse>
    {
        public async Task<GuardiaoCriarResponse> Handle(
            GuardiaoCriarRequest request, CancellationToken cancellationToken)
        {
            var validacao = new GuardiaoCriarValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var existeNomeGuardiao = await repositorioGuardiao.ExisteNomeAsync(request.Nome);

            if (existeNomeGuardiao)
                throw new Exception("Nome do guardião já está em uso");

            var guardiao = new Guardiao(request.Nome);

            var senhaHash = senhaHasher.HashPassword(
                guardiao,
                request.Senha
            );

            guardiao.DefineSenhaHash(senhaHash);

            var token = servicoToken.GerarToken(guardiao);

            await repositorioGuardiao.AdicionarAsync(guardiao);
            await repositorioGuardiao.CommitAsync();

            return new GuardiaoCriarResponse(guardiao.Id, token);
        }
    }
}
