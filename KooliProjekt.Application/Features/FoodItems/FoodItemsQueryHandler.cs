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

namespace KooliProjekt.Application.Features.FoodItems
{
    public class FoodItemsQueryHandler : IRequestHandler<FoodItemsQuery, OperationResult<PagedResult<FoodItem>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public FoodItemsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<FoodItem>>> Handle(FoodItemsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<FoodItem>>();
            result.Value = await _dbContext
                .FoodItems
                .OrderBy(list => list.Id)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
