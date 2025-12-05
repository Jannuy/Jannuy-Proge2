using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class MeasurmentUpsQuery : IRequest<OperationResult<PagedResult<MeasurmentUps>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
