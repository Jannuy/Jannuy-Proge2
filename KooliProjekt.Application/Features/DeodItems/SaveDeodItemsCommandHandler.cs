using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.DeodItems
{
    // 28.11
    // Kasutab IToDoListRepositoryt
    public class SaveDeodItemsCommandHandler : IRequestHandler<SaveDeodItemsCommand, OperationResult>
    {
        private readonly IDeodItemsRepository _deodItemsRepository;

        public SaveDeodItemsCommandHandler(IDeodItemsRepository deodItemsRepository)
        {
            _deodItemsRepository = deodItemsRepository;
        }

        public async Task<OperationResult> Handle(SaveDeodItemsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var list = new DeodItems();
            if(request.Id != 0)
            {
                list = await _deodItemsRepository.GetByIdAsync(request.Id);
            }

            list.Title = request.Title;

            await _deodItemsRepository.SaveAsync(list);

            return result;
        }
    }
}
