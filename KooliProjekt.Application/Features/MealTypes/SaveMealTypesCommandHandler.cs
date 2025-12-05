using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MealTypes
{
    public class SaveMealTypesCommandHandler : IRequestHandler<SaveMealTypesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveMealTypesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveMealTypesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var mealTypes = new MealType();
            if (request.Id != 0)
            {
                mealTypes = await _dbContext.MealTypes.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            mealTypes.Name = request.Name;

            if (request.Id == 0)
            {
                await _dbContext.MealTypes.AddAsync(mealTypes, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
