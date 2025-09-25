using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TvShowTrackerAPI.Data;
using TvShowTrackerAPI.Models;

namespace TvShowTrackerAPI.Workers
{
    public class TvShowWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly HttpClient _httpClient;

        public TvShowWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _httpClient = new HttpClient();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                await FetchAndStoreShows();

          
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task FetchAndStoreShows()
        {
            try
            {
                
                var response = await _httpClient.GetStringAsync("https://www.episodate.com/api/most-popular?page=1");

                using var doc = JsonDocument.Parse(response);
                var tvShows = doc.RootElement.GetProperty("tv_shows");

                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TvShowContext>();

                foreach (var showJson in tvShows.EnumerateArray())
                {
                    string externalId = showJson.GetProperty("id").GetInt32().ToString();

                    
                    bool exists = await context.Shows.AnyAsync(s => s.ExternalId == externalId);
                    if (exists) continue;

                    
                    var show = new Show
                    {
                        ExternalId = externalId,
                        Title = showJson.GetProperty("name").GetString(),
                        Country = showJson.GetProperty("country").GetString(),
                        Network = showJson.GetProperty("network").GetString(),
                        Status = showJson.GetProperty("status").GetString(),
                        ImageUrl = showJson.GetProperty("image_thumbnail_path").GetString(),

                        
                        Description = "",
                        Genres = "",
                        Type = "Scripted"
                    };

                    context.Shows.Add(show);
                }

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("Error fetching shows: " + ex.Message);
            }
        }
    }
}