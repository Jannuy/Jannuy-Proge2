using System.Threading.Tasks;
using KooliProjekt.Application.Features.TodoLists;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class MeasurmentUpsController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public MeasurmentUpsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] MeasurmentUpsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }
    }
}
