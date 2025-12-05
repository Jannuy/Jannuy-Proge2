using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.FoodEntry
{
    public class DeleteFoodEntryCommandHandler : IRequestHandler<DeleteFoodEntryCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteFoodEntryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteFoodEntryCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _dbContext
                .FoodEntries
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return result;
        }
    }
}
