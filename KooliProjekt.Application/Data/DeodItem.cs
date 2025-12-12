using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data
{
    public class DeodItem : Entity
    {
        [Key]
        [Required]
        [Unicode]
        public int Id { get; set; }
        [Required]
        public string FoodEntryItem { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Label { get; set; }
    }
}
