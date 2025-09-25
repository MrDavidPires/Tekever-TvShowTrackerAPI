namespace TvShowTrackerAPI.Models
{
    public class Episode
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public int SeasonId { get; set; }
        public Season Season { get; set; }
    }
}


