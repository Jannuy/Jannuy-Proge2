using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.FoodEntries
{
    [ApiController]
    [Route("[controller]")]
    public class FoodEntriesControllerˇ : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<FoodEntriesController> _logger;

        public FoodEntriesController(ILogger<FoodEntriesController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetFoodEntries")]
        public IEnumerable<FoodEntry> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new FoodEntry
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
