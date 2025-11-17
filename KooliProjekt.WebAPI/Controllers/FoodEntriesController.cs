using System.Threading.Tasks;
using KooliProjekt.Application.Features.TodoLists;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class FoodEntriesController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public FoodEntriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] FoodEntriesQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }
    }
}
