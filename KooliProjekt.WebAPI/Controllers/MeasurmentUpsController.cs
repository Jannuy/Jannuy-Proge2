using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.MeasurmentUps
{
    [ApiController]
    [Route("[controller]")]
    public class MeasurmentUpsController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<MeasurmentUpsController> _logger;

        public MeasurmentUpsController(ILogger<MeasurmentUpsController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetMeasurmentUps")]
        public IEnumerable<MeasurmentUp> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new MeasurmentUp
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

