using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace BibliotekaK32.DTOs
{
    public class CopyInputDTO
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int? BookId { get; set; }


    }
    public class CopyOutputDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("book")]
        public BookOutputDTO Book { get; set; } = null!;

    }
}
