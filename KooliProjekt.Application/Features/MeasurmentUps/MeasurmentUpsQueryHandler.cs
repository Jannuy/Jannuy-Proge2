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

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class MeasurmentUpsQueryHandler : IRequestHandler<MeasurmentUpsQuery, OperationResult<PagedResult<MeasurmentUps>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public MeasurmentUpsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<MeasurmentUps>>> Handle(MeasurmentUpsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MeasurmentUps>>();
            result.Value = await _dbContext
                .MeasurmentUps
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
