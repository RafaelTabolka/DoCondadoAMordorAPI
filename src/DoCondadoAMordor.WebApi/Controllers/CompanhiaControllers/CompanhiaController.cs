using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Ativar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Atualizar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Criar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Deletar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Desativar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Listar;
using DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Obter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoCondadoAMordor.WebApi.Controllers.CompanhiaControllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanhiaController(ISender mediator) : ControllerBase
    {
        [HttpGet("listar")]
        public async Task<IActionResult> ListarCompanhias()
        {
            var response = await mediator.Send(new CompanhiaListarRequest());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterCompanhiaPorId(
            [FromRoute] Guid id)
        {
            var request = new CompanhiaObterRequest(id);
            var response = await mediator.Send(request);
            return Ok(response);
        }

        [HttpPatch("ativar/{id}")]
        public async Task<IActionResult> AtivarCompanhia(
            [FromRoute] Guid id)
        {
            var request = new CompanhiaAtivarRequest(id);

            var response = await mediator.Send(request);
            return Ok(response);
        }

        [HttpPatch("desativar/{id}")]
        public async Task<IActionResult> DesativarCompanhia(
            [FromRoute] Guid id)
        {
            var request = new CompanhiaDesativarRequest(id);

            var response = await mediator.Send(request);
            return Ok(response);
        }

        [HttpPost("criar")]
        public async Task<IActionResult> CriarCompanhia(CompanhiaCriarRequest request)
        {
            var response = await mediator.Send(request);
            return Created("Criado", response);
        }

        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarCompanhia(CompanhiaAtualizarRequest request)
        {
            var response = await mediator.Send(request);

            return Ok(response);
        }

        //[Authorize(Roles = nameof(EnumPapelGuardiao.Administrador))]
        [HttpDelete("deletar/{id}")]
        public async Task<IActionResult> DeletarCompanhia(
            [FromRoute] Guid id)
        {
            var request = new CompanhiaDeletarRequest(id);
            var response = await mediator.Send(request);

            return Ok(response);
        }
    }
}
