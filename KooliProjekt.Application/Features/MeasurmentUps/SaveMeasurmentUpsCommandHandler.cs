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

            var list = new MeasurmentUp();
            if(request.Id != 0)
            {
                list = await _dbContext.MeasurmentUps.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.MeasurmentUps.Update(list);
            }
            else
            {
                await _dbContext.MeasurmentUps.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

