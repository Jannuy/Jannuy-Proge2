using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MeasurmentTypes
{
    public class SaveMeasurmentTypesCommandHandler : IRequestHandler<SaveMeasurmentTypesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveMeasurmentTypesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveMeasurmentTypesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var list = new MeasurmentType();
            if(request.Id != 0)
            {
                list = await _dbContext.MeasurmentTypes.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.MeasurmentTypes.Update(list);
            }
            else
            {
                await _dbContext.MeasurmentTypes.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

