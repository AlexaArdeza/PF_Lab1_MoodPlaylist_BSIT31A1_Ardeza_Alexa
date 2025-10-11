using System.ComponentModel.DataAnnotations;

namespace MoodPlaylistGenerator.Models
{
    public class Media
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? FilePath { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? MediaType { get; set; }
    }
}
