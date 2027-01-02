using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Cinemaa
    {
        [Key]
        public int CinemaId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }
        public string? CinemaLogo { get; set; }

        public string? Address { get; set; }

        public ICollection<Movie> Movies { get; set; }
            = new List<Movie>();
    }
}