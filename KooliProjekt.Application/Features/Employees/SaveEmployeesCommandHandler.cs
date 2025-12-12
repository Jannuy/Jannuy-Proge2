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

            var list = new Employee();
            if(request.Id != 0)
            {
                list = await _dbContext.Employees.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            list.Id = request.Id;

            if(request.Id != 0)
            {
                _dbContext.Employees.Update(list);
            }
            else
            {
                await _dbContext.Employees.AddAsync(list, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}

