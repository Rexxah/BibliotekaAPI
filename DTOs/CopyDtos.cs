using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class CopyDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("bookId")]
        public int BookId { get; set; }
        
        [JsonPropertyName("book")]
        public BookDto? Book { get; set; }
    }

    public class CreateCopyDto
    {
        [JsonPropertyName("bookId")]
        public int BookId { get; set; }
    }

    public class UpdateCopyDto
    {
        [JsonPropertyName("bookId")]
        public int BookId { get; set; }
    }
}
