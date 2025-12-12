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

namespace KooliProjekt.Application.Features.MealTypes
{
    public class MealTypesQueryHandler : IRequestHandler<MealTypesQuery, OperationResult<PagedResult<MealType>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public MealTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<MealType>>> Handle(MealTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MealType>>();
            result.Value = await _dbContext
                .MealTypes
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
