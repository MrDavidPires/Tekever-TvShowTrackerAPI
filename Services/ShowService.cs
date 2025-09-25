using System.Collections.Generic;
using System.Threading.Tasks;
using TvShowTrackerAPI.Models;
using TvShowTrackerAPI.Repositories;

namespace TvShowTrackerAPI.Services
{
    public class ShowService : IShowService
    {
        private readonly IShowRepository _repository;

        public ShowService(IShowRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Show>> GetAllShowsAsync()
        {
            return await Task.FromResult(_repository.GetAll());
        }

        public async Task<Show> GetShowByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddShowAsync(Show show)
        {
            await _repository.AddAsync(show);
        }

        public async Task UpdateShowAsync(Show show)
        {
            await _repository.UpdateAsync(show);
        }
    }
}
