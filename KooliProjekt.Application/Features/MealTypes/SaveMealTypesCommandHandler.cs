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

            var list = new MealType();
            if(request.Id != 0)
            {
                list = await _dbContext.MealTypes.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.MealTypes.Update(list);
            }
            else
            {
                await _dbContext.MealTypes.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

