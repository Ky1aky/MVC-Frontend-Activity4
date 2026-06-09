using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class TravelPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
    }
}