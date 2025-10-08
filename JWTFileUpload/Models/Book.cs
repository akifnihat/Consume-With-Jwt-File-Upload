namespace JWTFileUpload.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string? ImageFileName { get; set; }
        public Category? Category { get; set; }
    }
}
