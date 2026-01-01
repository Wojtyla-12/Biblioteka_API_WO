using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_API_WO.Models 
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Book> Books { get; set; } = new();
    }

    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Rok nie może być ujemny")]
        public int Year { get; set; }

        public int AuthorId { get; set; }

        public Author? Author { get; set; }

        [JsonIgnore]
        public List<Copy> Copies { get; set; } = new();
    }

    public class Copy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public string InventoryNumber { get; set; } = Guid.NewGuid().ToString();
    }
}