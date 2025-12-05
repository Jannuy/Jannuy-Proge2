using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.DeodItems
{
    // 15.11.2025
    // DeodItems kustutamise käsk
    public class DeleteDeodItemsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}