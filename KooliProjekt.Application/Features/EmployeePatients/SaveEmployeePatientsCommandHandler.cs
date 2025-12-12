using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class SaveEmployeePatientsCommandHandler : IRequestHandler<SaveEmployeePatientsCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveEmployeePatientsCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveEmployeePatientsCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var list = new EmployeePatient();
            if(request.Id != 0)
            {
                list = await _dbContext.EmployeePatients.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.EmployeePatients.Update(list);
            }
            else
            {
                await _dbContext.EmployeePatients.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

