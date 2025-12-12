using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class DeleteEmployeePatientsCommandHandler : IRequestHandler<DeleteEmployeePatientsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteEmployeePatientsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteEmployeePatientsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            await _dbContext
                .EmployeePatients
                .Where(t => t.Id == request.Id)
                .ExecuteDeleteAsync();
            
            return result;
        }
    }
}

