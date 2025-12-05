using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class SaveMeasurmentUpsCommandHandler : IRequestHandler<SaveMeasurmentUpsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveMeasurmentUpsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveMeasurmentUpsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var measurementUps = new MeasurmentUps();
            if (request.Id != 0)
            {
                measurementUps = await _dbContext.MeasurmentUps.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            measurementUps.EmployeeId = request.EmployeeId;
            measurementUps.MeasurmentTypeId = request.MeasurmentTypeId;
            measurementUps.Value = request.Value;
            measurementUps.MeasurmentDate = request.MeasurmentDate;

            if (request.Id == 0)
            {
                await _dbContext.MeasurmentUps.AddAsync(measurementUps, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
