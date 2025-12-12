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

namespace KooliProjekt.Application.Features.FoodEntrys
{
    public class FoodEntriesQueryHandler : IRequestHandler<FoodEntriesQuery, OperationResult<PagedResult<FoodEntry>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public FoodEntriesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<FoodEntry>>> Handle(FoodEntriesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<FoodEntry>>();
            result.Value = await _dbContext
                .FoodEntries
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
