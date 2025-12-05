using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.FoodEntry
{
    public class SaveFoodEntryCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public int FoodItemId { get; set; }
        public int MealTypeId { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal Quantity { get; set; }
    }
}
