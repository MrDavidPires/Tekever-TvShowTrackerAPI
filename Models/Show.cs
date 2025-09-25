using System.Collections.Generic;

namespace TvShowTrackerAPI.Models
{
    public class Show
    {
        public int Id { get; set; }
        public string ExternalId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genres { get; set; }
        public string Type { get; set; }

        public string Country { get; set; }
        public string Network { get; set; }
        public string Status { get; set; }
        public string ImageUrl { get; set; }

        public List<Season> Seasons { get; set; } = new List<Season>();
        public List<ShowActor> ShowActors { get; set; } = new List<ShowActor>();
        public List<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}




