using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.MealTypes
{
    [ApiController]
    [Route("[controller]")]
    public class MealTypesController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<MealTypesController> _logger;

        public MealTypesController(ILogger<MealTypesController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetMealTypes")]
        public IEnumerable<MealType> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new MealType
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

