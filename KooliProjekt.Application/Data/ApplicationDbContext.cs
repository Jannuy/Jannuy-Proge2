using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
   
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<DeodItem> DeodItems { get; set; }
        public DbSet<MeasurmentUp> MeasurmentUps { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<FoodEntry> FoodEntries { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<MeasurmentType> MeasurmentTypes { get; set; }
        public DbSet<EmployeePatient> EmployeePatients { get; set; }
        public DbSet<MealType> MealTypes { get; set; }
    }
}
