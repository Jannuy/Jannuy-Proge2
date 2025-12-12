using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodEntrys
{
    public class SaveFoodEntriesCommandHandler : IRequestHandler<SaveFoodEntriesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveFoodEntriesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveFoodEntriesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var list = new FoodEntry();
            if(request.Id != 0)
            {
                list = await _dbContext.FoodEntries.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.FoodEntries.Update(list);
            }
            else
            {
                await _dbContext.FoodEntries.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

