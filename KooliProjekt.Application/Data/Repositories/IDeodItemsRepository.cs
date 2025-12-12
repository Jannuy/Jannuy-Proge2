using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IDeodItemsRepository
    {
        Task<DeodItem> GetByIdAsync(int id);
        Task SaveAsync(DeodItem list);
        Task DeleteAsync(DeodItem entity);
    }
}