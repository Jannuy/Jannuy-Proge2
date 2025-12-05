using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KooliProjekt.WebAPI.EmployeePatients
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeePatientsController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<EmployeePatientsController> _logger;

        public EmployeePatientsController(ILogger<EmployeePatientsController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetEmployeePatients")]
        public IEnumerable<EmployeePatient> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new EmployeePatient
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
