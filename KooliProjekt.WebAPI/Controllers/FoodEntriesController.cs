using System.Threading.Tasks;
using KooliProjekt.Application.Features.FoodEntrys;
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
        [Route("List")]
        public async Task<IActionResult> List([FromQuery] FoodEntriesQuery query)
        {
            var response = await _mediator.Send(query);

            return Result(response);
        }

        [HttpGet]
        [Route("Get")]
        public async Task<IActionResult> Get(int id)
        {
            var query = new GetFoodEntriesQuery() { Id = id };
            var response = await _mediator.Send(query);

            return Result(response);
        }

        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save(SaveFoodEntriesCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }
        
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(DeleteFoodEntriesCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }
    }
}