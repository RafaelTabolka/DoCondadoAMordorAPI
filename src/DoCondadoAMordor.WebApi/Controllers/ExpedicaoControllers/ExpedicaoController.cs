using DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Atualizar;
using DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Criar;
using DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Listar;
using DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Obter;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoCondadoAMordor.WebApi.Controllers.ExpedicaoControllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpedicaoController(ISender mediator) : ControllerBase
    {
        [HttpGet("listar")]
        public async Task<IActionResult> ListarExpedicoes()
        {
            var request = new ExpedicaoListarRequest();
            var response = await mediator.Send(request);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterExpedicaoPorId(
            [FromRoute] Guid id)
        {
            var request = new ExpedicaoObterRequest(id);
            var response = await mediator.Send(request);

            return Ok(response);
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> CadastrarExpedicao(ExpedicaoCriarRequest request)
        {
            var response = await mediator.Send(request);

            return Created("Criado", response);
        }

        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarExpedicao(ExpedicaoAtualizarRequest request)
        {
            var response = await mediator.Send(request);

            return Ok(response);
        }
    }
}
