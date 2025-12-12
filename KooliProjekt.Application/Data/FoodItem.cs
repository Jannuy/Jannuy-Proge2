using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data
{
    public class FoodItem : Entity
    {
        [Key]
        [Required]
        [Unicode]
        public int Id { get; set; }
        [Required]
        [Unicode]
        [MaxLength(150)]
        public string Name { get; set; }
        [Required]
        public int ServingSize { get; set; }
        [Required]
        public int ServingUnit { get; set; }
        [Required]
        public string Energy_Kcal_Per_Serving_Sugars_G_Per_Carbs_G { get; set; }
    }
}
