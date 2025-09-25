using System.Collections.Generic;
using System.Threading.Tasks;
using TvShowTrackerAPI.Models;

namespace TvShowTrackerAPI.Services
{
    public interface IShowService
    {
        Task<IEnumerable<Show>> GetAllShowsAsync();
        Task<Show> GetShowByIdAsync(int id);
        Task AddShowAsync(Show show);
        Task UpdateShowAsync(Show show);
    }
}