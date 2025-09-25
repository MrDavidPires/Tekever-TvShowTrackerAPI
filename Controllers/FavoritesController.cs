using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TvShowTrackerAPI.Data;
using TvShowTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TvShowTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly TvShowContext _context;

        public FavoritesController(TvShowContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var favs = await _context.Favorites.Include(f => f.Show).ToListAsync();
            return Ok(favs);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] int showId)
        {
            var show = await _context.Shows.FindAsync(showId);
            if (show == null) return NotFound();

            var favorite = new Favorite { ShowId = showId };
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = favorite.Id }, favorite);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remove(int id)
        {
            var favorite = await _context.Favorites.FindAsync(id);
            if (favorite == null) return NotFound();

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}