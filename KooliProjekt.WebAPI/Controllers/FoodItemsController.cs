using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.FoodItems
{
    [ApiController]
    [Route("[controller]")]
    public class FoodItemsController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<FoodItemsController> _logger;

        public FoodItemsController(ILogger<FoodItemsController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetFoodItems")]
        public IEnumerable<FoodItem> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new FoodItem
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

