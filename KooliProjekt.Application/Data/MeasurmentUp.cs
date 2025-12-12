using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data
{
    public class MeasurmentUp : Entity
    {
        [Key]
        [Required]
        [Unicode]
        public int Id { get; set; }
        [Required]
        public int MeasurmentTypeId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public DateTime MeasuredAt { get; set; }
        public string Notes { get; set; }
    }
}
