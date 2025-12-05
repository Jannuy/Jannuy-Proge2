using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.FoodEntry
{
    public class GetFoodEntryQueryHandler : IRequestHandler<GetFoodEntryQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetFoodEntryQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetFoodEntryQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var foodEntry = await _dbContext.FoodEntries.FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = foodEntry?.Id,
                Name = foodEntry?.Name
            };

            return result;
        }
    }
}
