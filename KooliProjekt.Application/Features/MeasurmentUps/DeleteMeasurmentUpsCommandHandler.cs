using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class DeleteMeasurmentUpsCommandHandler : IRequestHandler<DeleteMeasurmentUpsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteMeasurmentUpsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteMeasurmentUpsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            await _dbContext
                .MeasurmentUps
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();
            
            return result;
        }
    }
}

