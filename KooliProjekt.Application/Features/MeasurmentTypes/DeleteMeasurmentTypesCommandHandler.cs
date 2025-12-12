using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.MeasurmentTypes
{
    public class DeleteMeasurmentTypesCommandHandler : IRequestHandler<DeleteMeasurmentTypesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteMeasurmentTypesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteMeasurmentTypesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            await _dbContext
                .MeasurmentTypes
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();
            
            return result;
        }
    }
}

