using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class DeleteMeasurmentUpsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}

