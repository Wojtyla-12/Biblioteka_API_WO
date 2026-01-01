using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_API_WO.DTOs
{
    public class AuthorDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;
    }

    public class CreateUpdateAuthorDto
    {
        [JsonPropertyName("id")]
        public object? Id { get; set; }

        [Required]
        [MinLength(1)]
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;
    }

    public class BookDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public int Year { get; set; }

        [JsonPropertyName("author")]
        public AuthorDto Author { get; set; } = null!;
    }

    public class CreateUpdateBookDto
    {
        [JsonPropertyName("id")]
        public object? Id { get; set; }

        [Required]
        [MinLength(1)]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        [JsonPropertyName("year")]
        public int Year { get; set; }

        [Required]
        [JsonPropertyName("authorId")]
        public int AuthorId { get; set; }
    }
}