using System.ComponentModel.DataAnnotations;

namespace GameCatalogue.Domain.Entities
{
    public class VideoGame : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Publisher { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [MaxLength(50)]
        public string? Genre { get; set; }

        [Range(0, 10)]
        public decimal? Rating { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Platform { get; set; }

        public decimal? Price { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
