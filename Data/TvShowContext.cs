//using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using TvShowTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TvShowTrackerAPI.Data
{
    public class TvShowContext : DbContext
    {
        public TvShowContext(DbContextOptions<TvShowContext> options) : base(options) { }

        /*Tables in the database*/
        public DbSet<Show> Shows { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<ShowActor> ShowActors { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShowActor>().HasKey(sa => new { sa.ShowId, sa.ActorId });
        }
    }
}
