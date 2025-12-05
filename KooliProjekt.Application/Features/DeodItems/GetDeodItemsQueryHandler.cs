using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.DeodItems
{
    // 28.11
    // Kasutab DeodItemsRepositoryt
    public class GetDeoditemsQueryHandler : IRequestHandler<GetDeoditemsQueryHandler, OperationResult<object>>
    {
        private readonly IDeodItemsRepository _deodItemsRepository;

        public GetDeoditemsQueryHandler(IDeodItemsRepository deodItemsRepository)
        {
            _deodItemsRepository = _deodItemsRepository;
        }

        public async Task<OperationResult<object>> Handle(GetDeoditemsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var list = await _deodItemsRepository.GetByIdAsync(request.Id);

            result.Value = new // Anonymous object
            {
                Id = list.Id,
                Title = list.Title,
                Items = list.Items.Select(item => new
                {
                    Id = item.Id,
                    Title = item.Title,
                    IsDone = item.IsDone
                })
            };

            return result;
        }
    }
}