using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeePatient
{
    public class SaveEmployeePatientCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int PatientId { get; set; }
    }
}
