using System.Threading.Tasks;
using KooliProjekt.Application.Features.FoodItems;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class FoodItemsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public FoodItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> List([FromQuery] FoodItemsQuery query)
        {
            var response = await _mediator.Send(query);

            return Result(response);
        }

        [HttpGet]
        [Route("Get")]
        public async Task<IActionResult> Get(int id)
        {
            var query = new GetFoodItemsQuery() { Id = id };
            var response = await _mediator.Send(query);

            return Result(response);
        }

        [HttpPost]
        [Route("Save")]
        public async Task<IActionResult> Save(SaveFoodItemsCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }
        
        [HttpDelete]
        [Route("Delete")]
        public async Task<IActionResult> Delete(DeleteFoodItemsCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }
    }
}