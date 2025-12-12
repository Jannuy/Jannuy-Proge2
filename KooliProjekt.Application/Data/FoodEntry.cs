using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data
{
    public class FoodEntry : Entity
    {
        [Key]
        [Required]
        [Unicode]
        public int Id { get; set; }
        [Required]
        public string FoodEntryItem { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
    }
}
