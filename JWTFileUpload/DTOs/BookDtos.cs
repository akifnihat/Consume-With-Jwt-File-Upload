using System.ComponentModel.DataAnnotations;

namespace JWTFileUpload.DTOs
{
    public class BookCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        [Required]
        public int CategoryId { get; set; }
        public IFormFile? Image { get; set; }
    }

    public class BookUpdateDto : BookCreateDto
    {
        public int Id { get; set; }
        public bool RemoveImage { get; set; }
    }
}
