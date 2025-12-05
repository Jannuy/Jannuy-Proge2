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

            var measurementTypes = new MeasurmentTypes();
            if (request.Id != 0)
            {
                measurementTypes = await _dbContext.MeasurmentTypes.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            measurementTypes.Name = request.Name;

            if (request.Id == 0)
            {
                await _dbContext.MeasurmentTypes.AddAsync(measurementTypes, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
