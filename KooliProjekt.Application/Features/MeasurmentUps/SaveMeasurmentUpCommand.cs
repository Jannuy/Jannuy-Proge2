using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.MeasurmentUps
{
    public class SaveMeasurmentUpsCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int MeasurmentTypeId { get; set; }
        public decimal Value { get; set; }
        public DateTime MeasurmentDate { get; set; }
    }
}
