using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.DeodItems
{
    public class DeleteDeodItemsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}