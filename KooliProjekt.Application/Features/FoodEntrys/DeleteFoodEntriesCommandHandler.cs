using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.FoodEntrys
{
    public class DeleteFoodEntriesCommandHandler : IRequestHandler<DeleteFoodEntriesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteFoodEntriesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteFoodEntriesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            await _dbContext
                .FoodEntries
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();
            
            return result;
        }
    }
}

