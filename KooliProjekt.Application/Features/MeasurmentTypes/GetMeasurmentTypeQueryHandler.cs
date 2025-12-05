using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.MeasurmentTypes
{
    public class GetMeasurmentTypesQueryHandler : IRequestHandler<GetMeasurmentTypesQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetMeasurmentTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetMeasurmentTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var measurmentTypes = await _dbContext.MeasurmentTypes.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = measurmentTypes?.Id,
                Name = measurmentTypes?.Name
            };

            return result;
        }
    }
}
