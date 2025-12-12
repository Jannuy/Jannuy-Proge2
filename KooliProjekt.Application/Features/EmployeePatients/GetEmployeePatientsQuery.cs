using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeePatients
{
    public class GetEmployeePatientsQuery : IRequest<OperationResult<object>>
    {
        public int Id { get; set; }
    }
}

