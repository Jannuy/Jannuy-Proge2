using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.MealTypes
{
    public class GetMealTypesQueryHandler : IRequestHandler<GetMealTypesQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetMealTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetMealTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var mealTypes = await _dbContext.MealTypes.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = mealTypes?.Id,
                Name = mealTypes?.Name
            };

            return result;
        }
    }
}
