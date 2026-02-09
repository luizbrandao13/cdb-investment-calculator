using Cdb.Application;
using Microsoft.AspNetCore.Mvc;

namespace Cdb.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CdbController : ControllerBase
    {
        private readonly ICdbCalculateService _service;

        public CdbController(ICdbCalculateService service)
        {
            _service = service;
        }

        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CommandResultResponse<CdbCalculateResult>), 200)]
        [ProducesResponseType(typeof(CommandResultResponse<CdbCalculateResult>), 400)]
        public IActionResult Calculate([FromBody] CdbCalculateRequest request)
        {
            if (request == null)
                return BadRequest(new CommandResultResponse<CdbCalculateResult>(
                    new Cdb.Domain.BadRequestError("INVALID_REQUEST", "Corpo da requisição inválido."),
                    CommandResultStatus.InvalidInput));

            var response = _service.Calculate(request);
            return MapToActionResult(response);
        }

        private static IActionResult MapToActionResult(CommandResultResponse<CdbCalculateResult> response)
        {
            return response.Status switch
            {
                CommandResultStatus.Ok => new OkObjectResult(response),
                CommandResultStatus.InvalidInput => new BadRequestObjectResult(response),
                CommandResultStatus.NotFound => new NotFoundObjectResult(response),
                CommandResultStatus.BusinessError => new ObjectResult(response) { StatusCode = 422 },
                CommandResultStatus.AlreadyExists => new BadRequestObjectResult(response),
                CommandResultStatus.MethodNotAllowed => new ObjectResult(response) { StatusCode = 405 },
                _ => new ObjectResult(response) { StatusCode = 500 }
            };
        }
    }
}
