using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.FoodItem
{
    public class GetFoodItemsQueryHandler : IRequestHandler<GetFoodItemsQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetFoodItemsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetFoodItemsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var foodItem = await _dbContext.FoodItems.FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = foodItem?.Id,
                Name = foodItem?.Name
            };

            return result;
        }
    }
}
