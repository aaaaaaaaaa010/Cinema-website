using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }

        public string ImgUrl { get; set; }

        public string? TrailerUrl { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public MovieStatus MovieStatus { get; set; }

        // Category
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // Cinema
        public int CinemaId { get; set; }
        public Cinemaa Cinema { get; set; }

        // Actors
        public ICollection<ActorMovie> ActorMovies { get; set; }
            = new List<ActorMovie>();
    }
}