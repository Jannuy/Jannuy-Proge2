using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class EmployeePatientsQueryHandler : IRequestHandler<EmployeePatientsQuery, OperationResult<PagedResult<EmployeePatients>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public EmployeePatientsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<EmployeePatients>>> Handle(EmployeePatientsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<EmployeePatients>>();
            result.Value = await _dbContext
                .EmployeePatients
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
