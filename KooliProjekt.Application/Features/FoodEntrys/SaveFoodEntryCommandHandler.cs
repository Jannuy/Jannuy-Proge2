using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodEntry
{
    public class SaveFoodEntryCommandHandler : IRequestHandler<SaveFoodEntryCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveFoodEntryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveFoodEntryCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var foodEntry = new FoodEntry();
            if (request.Id != 0)
            {
                foodEntry = await _dbContext.FoodEntries.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            foodEntry.FoodItemId = request.FoodItemId;
            foodEntry.MealTypeId = request.MealTypeId;
            foodEntry.EntryDate = request.EntryDate;
            foodEntry.Quantity = request.Quantity;

            if (request.Id == 0)
            {
                await _dbContext.FoodEntries.AddAsync(foodEntry, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
