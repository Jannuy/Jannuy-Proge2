using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodEntry
{
    public class GetFoodEntryQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}
