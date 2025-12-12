using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodEntrys
{
    public class DeleteFoodEntriesCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}

