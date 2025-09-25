using System.Linq;
using System.Threading.Tasks;
using TvShowTrackerAPI.Models;

namespace TvShowTrackerAPI.Repositories
{
    public interface IShowRepository
    {
        Task<Show> GetByIdAsync(int id);
        IQueryable<Show> GetAll();
        Task AddAsync(Show show);
        Task UpdateAsync(Show show);
    }
}
