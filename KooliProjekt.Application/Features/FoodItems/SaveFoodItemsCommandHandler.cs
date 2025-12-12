using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItems
{
    public class SaveFoodItemsCommandHandler : IRequestHandler<SaveFoodItemsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveFoodItemsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveFoodItemsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var list = new FoodItem();
            if(request.Id != 0)
            {
                list = await _dbContext.FoodItems.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.FoodItems.Update(list);
            }
            else
            {
                await _dbContext.FoodItems.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

