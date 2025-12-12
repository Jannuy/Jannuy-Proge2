using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class DeleteEmployeePatientsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}

