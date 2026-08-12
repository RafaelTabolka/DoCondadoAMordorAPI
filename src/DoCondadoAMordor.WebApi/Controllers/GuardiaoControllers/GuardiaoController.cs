using DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Criar;
using DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Listar;
using DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Login;
using DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Obter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoCondadoAMordor.WebApi.Controllers.GuardiaoControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuardiaoController(ISender mediator) : ControllerBase
    {
        [Authorize]
        [HttpGet("listar")]
        public async Task<IActionResult> ListarGuardioes()
        {
            var request = new GuardiaoListarRequest();
            var response = await mediator.Send(request);
            return Ok(response);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterGuardiaoPorId(
            [FromRoute] Guid id)
        {
            var request = new GuardiaoObterRequest(id);
            var response = await mediator.Send(request);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("cadastrar")]
        public async Task<IActionResult> CadastrarGuardiao(GuardiaoCriarRequest request)
        {
            var response = await mediator.Send(request);
            return Created("Criado", response);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> LoginGuardiao(GuardiaoLoginRequest request)
        {
            var response = await mediator.Send(request);
            return Created("Acesso autorizado", response);
        }
    }
}
