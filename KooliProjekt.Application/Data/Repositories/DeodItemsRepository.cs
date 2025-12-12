using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class DeodItemsRepository : BaseRepository<DeodItem>, IDeodItemsRepository
    {
        public DeodItemsRepository(ApplicationDbContext dbContext) : 
            base(dbContext)
        {
        }
        
        public override async Task<DeodItem> GetByIdAsync(int id)
        {
            return await DbContext
                .DeodItems
                .Include(list => list.Name)
                .Where(list => list.Id == id)
                .FirstOrDefaultAsync();
        }
    }
}