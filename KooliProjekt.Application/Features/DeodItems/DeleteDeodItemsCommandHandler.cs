using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.DeodItems
{
    // 15.11.2025
    // Kustutamise käsu händler
    public class DeleteDeodItemsCommandHandler : IRequestHandler<DeleteDeodItemsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteDeodItemsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteDeodItemsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            await _dbContext
                .DeodItems
                .Where(t => t.DeodItemsId == request.Id)
                .ExecuteDeleteAsync();

            await _dbContext
                .DeodItems
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();

            return result;
        }
    }
}