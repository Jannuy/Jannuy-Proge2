using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.FoodItem
{
    public class DeleteFoodItemCommandHandler : IRequestHandler<DeleteFoodItemCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteFoodItemCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteFoodItemCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _dbContext
                .FoodItems
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return result;
        }
    }
}
