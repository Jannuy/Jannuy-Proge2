using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItems
{
    public class GetFoodItemsQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}

