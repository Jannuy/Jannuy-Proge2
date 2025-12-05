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

namespace KooliProjekt.Application.Features.DeodItems
{
    public class DeodItemsQueryHandler : IRequestHandler<DeodItemsQuery, OperationResult<PagedResult<DeodItems>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public DeodItemsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<DeodItems>>> Handle(DeodItemsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<DeodItems>>();

            result.Value = await _dbContext
                .DeodItems  
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
