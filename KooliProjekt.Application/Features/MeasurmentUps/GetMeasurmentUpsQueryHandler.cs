using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class GetMeasurmentUpsQueryHandler : IRequestHandler<GetMeasurmentUpsQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetMeasurmentUpsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetMeasurmentUpsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var list = await _dbContext.MeasurmentUps.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = list.Id,
            };

            return result;
        }
    }
}

