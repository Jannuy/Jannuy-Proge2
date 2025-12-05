using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItem
{
    public class SaveFoodItemCommandHandler : IRequestHandler<SaveFoodItemCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveFoodItemCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveFoodItemCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var foodItem = new FoodItem();
            if (request.Id != 0)
            {
                foodItem = await _dbContext.FoodItems.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            foodItem.Name = request.Name;
            foodItem.Calories = request.Calories;
            foodItem.Protein = request.Protein;
            foodItem.Fat = request.Fat;
            foodItem.Carbohydrate = request.Carbohydrate;

            if (request.Id == 0)
            {
                await _dbContext.FoodItems.AddAsync(foodItem, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
