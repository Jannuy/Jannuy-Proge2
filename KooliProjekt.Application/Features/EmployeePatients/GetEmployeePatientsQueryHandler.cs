using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class GetEmployeePatientsQueryHandler : IRequestHandler<GetEmployeePatientsQuery, OperationResult<object>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetEmployeePatientsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<object>> Handle(GetEmployeePatientsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<object>();
            var list = await _dbContext.EmployeePatients.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            result.Value = new
            {
                Id = list.Id,
            };

            return result;
        }
    }
}

