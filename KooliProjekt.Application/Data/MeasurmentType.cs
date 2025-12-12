using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data
{
    public class MeasurmentType : Entity
    {
        [Key]
        [Required]
        [Unicode]
        public int Id { get; set; }
        [Required]
        public int Code { get; set; }
        [Required]
        [MaxLength(100)]
        public string Description { get; set; }
    }
}
