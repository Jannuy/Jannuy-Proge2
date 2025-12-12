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
    public class GetDeodItemsQueryHandler : IRequestHandler<GetDeodItemsQuery, OperationResult<object>>
    {
        private readonly IDeodItemsRepository _deodItemsRepository;

        public GetDeodItemsQueryHandler(IDeodItemsRepository deodItemsRepository)
        {
            _deodItemsRepository = deodItemsRepository;
        }

        public async Task<OperationResult<object>> Handle(GetDeodItemsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var list = await _deodItemsRepository.GetByIdAsync(request.Id);

            result.Value = new
            {
                Id = list.Id,
                Name = list.Name,
            };

            return result;
        }
    }
}