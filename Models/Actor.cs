using System.Collections.Generic;

namespace TvShowTrackerAPI.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<ShowActor> ShowActors { get; set; } = new List<ShowActor>();
    }
}

