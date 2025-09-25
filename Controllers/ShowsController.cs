using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TvShowTrackerAPI.Services;

namespace TvShowTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private readonly IShowService _service;

        public ShowsController(IShowService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shows = await _service.GetAllShowsAsync();
            return Ok(shows);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var show = await _service.GetShowByIdAsync(id);
            if (show == null) return NotFound();
            return Ok(show);
        }
    }
}