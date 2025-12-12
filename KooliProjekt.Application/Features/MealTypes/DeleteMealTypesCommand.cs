using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MealTypes
{
    public class DeleteMealTypesCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}

