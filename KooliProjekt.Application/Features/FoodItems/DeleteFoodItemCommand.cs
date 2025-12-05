using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItem
{
    public class DeleteFoodItemCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
