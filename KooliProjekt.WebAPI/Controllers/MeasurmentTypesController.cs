using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.MeasurmentTypes
{
    [ApiController]
    [Route("[controller]")]
    public class MeasurmentTypesController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<MeasurmentTypesController> _logger;

        public MeasurmentTypesController(ILogger<MeasurmentTypesController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetMeasurmentTypes")]
        public IEnumerable<MeasurmentType> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new MeasurmentType
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

