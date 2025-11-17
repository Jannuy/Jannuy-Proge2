using System.Threading.Tasks;
using KooliProjekt.Application.Features.TodoLists;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class DeodItemsController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public DeodItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] DeodItemsQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }
    }
}
