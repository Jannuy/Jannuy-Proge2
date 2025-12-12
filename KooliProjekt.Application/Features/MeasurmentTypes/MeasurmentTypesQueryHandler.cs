﻿using System;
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

namespace KooliProjekt.Application.Features.MeasurmentTypes
{
    public class MeasurmentTypesQueryHandler : IRequestHandler<MeasurmentTypesQuery, OperationResult<PagedResult<MeasurmentType>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public MeasurmentTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<MeasurmentType>>> Handle(MeasurmentTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MeasurmentType>>();
            result.Value = await _dbContext
                .MeasurmentTypes
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
