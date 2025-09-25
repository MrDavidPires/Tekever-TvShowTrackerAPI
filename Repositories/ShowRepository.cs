using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TvShowTrackerAPI.Data;
using TvShowTrackerAPI.Models;

namespace TvShowTrackerAPI.Repositories
{
    public class ShowRepository : IShowRepository
    {
        private readonly TvShowContext _context;
        public ShowRepository(TvShowContext context)
        {
            _context = context;
        }

        public async Task<Show> GetByIdAsync(int id)
        {
            return await _context.Shows
                .Include(s => s.ShowActors)
                    .ThenInclude(sa => sa.Actor)
                .Include(s => s.Seasons)
                    .ThenInclude(se => se.Episodes)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public IQueryable<Show> GetAll()
        {
            return _context.Shows
                .Include(s => s.ShowActors)
                    .ThenInclude(sa => sa.Actor)
                .Include(s => s.Seasons)
                    .ThenInclude(se => se.Episodes)
                .AsQueryable();
        }

        public async Task AddAsync(Show show)
        {
            _context.Shows.Add(show);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Show show)
        {
            _context.Shows.Update(show);
            await _context.SaveChangesAsync();
        }
    }
}
