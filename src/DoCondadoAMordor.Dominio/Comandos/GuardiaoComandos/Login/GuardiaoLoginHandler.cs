using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IServico;
using MediatR;
using Microsoft.AspNetCore.Identity;
using ValidationException = FluentValidation.ValidationException;

namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Login
{
    internal class GuardiaoLoginHandler(
        IRepositorioGuardiao repositorioGuardiao,
        IPasswordHasher<Guardiao> senhaHasher,
        IServicoToken servicoToken) :
        IRequestHandler<GuardiaoLoginRequest, GuardiaoLoginResponse>
    {
        public async Task<GuardiaoLoginResponse> Handle(
            GuardiaoLoginRequest request, CancellationToken cancellationToken)
        {
            var validacao = new GuardiaoLoginValidation();

            var validacaoResponse = validacao.Validate(request);

            if (!validacaoResponse.IsValid)
                throw new ValidationException(validacaoResponse.Errors);

            var guardiao = await repositorioGuardiao.ObterGuardiaoPorNomeAsync(request.Nome);

            if (guardiao == null)
                throw new UnauthorizedAccessException("Nome do guardião ou senha inválidos");

            var resultadoSenha =
                senhaHasher.VerifyHashedPassword(
                        guardiao,
                        guardiao.Senha,
                        request.Senha
                );

            if (resultadoSenha == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Nome do guardião ou senha inválidos");

            var token = servicoToken.GerarToken(guardiao);

            return new GuardiaoLoginResponse(guardiao.Id, token);
        }
    }
}
