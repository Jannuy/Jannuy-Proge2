using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Employees
{
    public class SaveEmployeesCommandHandler : IRequestHandler<SaveEmployeesCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveEmployeesCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveEmployeesCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var employee = new Employee();
            if (request.Id != 0)
            {
                employee = await _dbContext.Employees.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.Email = request.Email;

            if (request.Id == 0)
            {
                await _dbContext.Employees.AddAsync(employee, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
