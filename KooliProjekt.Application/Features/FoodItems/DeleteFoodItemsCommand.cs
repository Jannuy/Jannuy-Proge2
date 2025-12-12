using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItems
{
    public class DeleteFoodItemsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}

