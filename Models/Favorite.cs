namespace TvShowTrackerAPI.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        /*could link to a User in the future*/
        public string UserId { get; set; }

       
        public int ShowId { get; set; }
        public Show Show { get; set; }
    }
}
