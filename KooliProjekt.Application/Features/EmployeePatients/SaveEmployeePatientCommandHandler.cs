using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeePatient
{
    public class SaveEmployeePatientCommandHandler : IRequestHandler<SaveEmployeePatientCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveEmployeePatientCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveEmployeePatientCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var employeePatient = new EmployeePatient();
            if (request.Id != 0)
            {
                employeePatient = await _dbContext.EmployeePatients.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
            }

            employeePatient.EmployeeId = request.EmployeeId;
            employeePatient.PatientId = request.PatientId;

            if (request.Id == 0)
            {
                await _dbContext.EmployeePatients.AddAsync(employeePatient, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
