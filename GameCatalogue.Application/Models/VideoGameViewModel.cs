namespace GameCatalogue.Application.Models
{
    public class VideoGameViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? Genre { get; set; }
        public decimal? Rating { get; set; }
        public string? Description { get; set; }
        public string? Platform { get; set; }
        public decimal? Price { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateVideoGameViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? Genre { get; set; }
        public decimal? Rating { get; set; }
        public string? Description { get; set; }
        public string? Platform { get; set; }
        public decimal? Price { get; set; }
    }

    public class UpdateVideoGameViewModel : CreateVideoGameViewModel
    {
        public int Id { get; set; }
    }
}
