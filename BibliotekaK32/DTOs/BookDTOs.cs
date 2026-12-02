
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace BibliotekaK32.DTOs
{
    public class BookInputDTO
    {
        [Required(AllowEmptyStrings = false)]
        [JsonPropertyNameAttribute("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        [JsonPropertyNameAttribute("year")]
        public int? Year { get; set; }

        [Required]
        [JsonPropertyNameAttribute("authorId")]
        public int? AuthorId { get; set; } 
    }

    public class BookOutputDTO
    {
        [JsonPropertyNameAttribute("id")]
        public int Id { get; set; }

        [JsonPropertyNameAttribute("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyNameAttribute("year")]
        public int Year { get; set; }

        [JsonPropertyName("author")]
        public AuthorOutputDTO Author { get; set; } = null!;
    }
}
