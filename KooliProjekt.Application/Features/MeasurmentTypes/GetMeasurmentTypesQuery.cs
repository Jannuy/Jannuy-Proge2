using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MeasurmentTypes
{
    public class GetMeasurmentTypesQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}

