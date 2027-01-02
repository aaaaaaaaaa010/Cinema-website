using Cinema.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Data
{
        public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
        {
            public ApplicationDbContext(
                DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }


            public DbSet<Movie> Movies { get; set; }

            public DbSet<Actor> Actors { get; set; }

            public DbSet<ActorMovie> ActorMovies { get; set; }

            public DbSet<Cinemaa> Cinemas { get; set; }

            public DbSet<Category> Categories { get; set; }
            public DbSet<ShoppingCart> shoppingCarts { get; set; }
 


        protected override void OnModelCreating(
                ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);


                // =========================
                // ActorMovie Primary Key
                // =========================

                modelBuilder.Entity<ActorMovie>()
                    .HasKey(x => new
                    {
                        x.MovieId,
                        x.ActorId
                    });


                // =========================
                // Movie -> ActorMovie
                // =========================

                modelBuilder.Entity<ActorMovie>()
                    .HasOne(x => x.Movie)
                    .WithMany(x => x.ActorMovies)
                    .HasForeignKey(x => x.MovieId)
                    .OnDelete(DeleteBehavior.Cascade);


                // =========================
                // Actor -> ActorMovie
                // =========================

                modelBuilder.Entity<ActorMovie>()
                    .HasOne(x => x.Actor)
                    .WithMany(x => x.ActorMovies)
                    .HasForeignKey(x => x.ActorId)
                    .OnDelete(DeleteBehavior.Cascade);


                // =========================
                // Category -> Movie
                // =========================

                modelBuilder.Entity<Movie>()
                    .HasOne(x => x.Category)
                    .WithMany(x => x.Movies)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);


                // =========================
                // Cinema -> Movie
                // =========================

                modelBuilder.Entity<Movie>()
                    .HasOne(x => x.Cinema)
                    .WithMany(x => x.Movies)
                    .HasForeignKey(x => x.CinemaId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }
    

}
