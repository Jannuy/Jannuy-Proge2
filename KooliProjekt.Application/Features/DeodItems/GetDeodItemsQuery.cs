using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.DeodItems
{
    public class GetDeodItemsQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}