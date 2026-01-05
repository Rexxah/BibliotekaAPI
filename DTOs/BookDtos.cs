using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class BookDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        
        [JsonPropertyName("year")]
        public int Year { get; set; }
        
        [JsonPropertyName("author")]
        public AuthorDto? Author { get; set; }
    }

    public class CreateBookDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        
        [JsonPropertyName("year")]
        public int Year { get; set; }
        
        [JsonPropertyName("authorId")]
        public int AuthorId { get; set; }
    }

    public class UpdateBookDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        
        [JsonPropertyName("year")]
        public int Year { get; set; }
        
        [JsonPropertyName("authorId")]
        public int AuthorId { get; set; }
    }
}
