using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.FoodItem
{
    public class FoodItemsQuery : IRequest<OperationResult<PagedResult<FoodItem>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
