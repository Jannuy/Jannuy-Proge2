using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.FoodItems
{
    public class DeleteFoodItemsCommandHandler : IRequestHandler<DeleteFoodItemsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteFoodItemsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteFoodItemsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            await _dbContext
                .FoodItems
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();
            
            return result;
        }
    }
}

