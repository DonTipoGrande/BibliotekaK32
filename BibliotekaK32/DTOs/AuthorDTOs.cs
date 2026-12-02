using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaK32.DTOs
{
    
        public class AuthorInputDTO//tu mowimy dokladnie co przyjmujemy od klienta
        {
            [Required(AllowEmptyStrings = false)]
            [JsonPropertyNameAttribute("first_name")]
            public string FirstName {  get; set; } = string.Empty;

            [Required(AllowEmptyStrings = false)]
            [JsonPropertyNameAttribute("last_name")]
            public string LastName { get; set; } = string.Empty;

        }

        public class AuthorOutputDTO
        {
            [JsonPropertyNameAttribute("id")]
            public int Id { get; set; }

            [JsonPropertyName("first_name")]
            public string FirstName { get; set; }= string.Empty;

            [JsonPropertyName("last_name")]
            public string LastName { get; set; } = string.Empty;
        }
       
    }

