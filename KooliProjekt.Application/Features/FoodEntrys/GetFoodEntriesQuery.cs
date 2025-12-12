using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodEntrys
{
    public class GetFoodEntriesQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}

