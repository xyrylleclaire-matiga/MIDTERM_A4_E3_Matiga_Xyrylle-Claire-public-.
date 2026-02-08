using System.ComponentModel.DataAnnotations;

namespace RandomQuoteApi.Models;

public class QuoteDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class CreateQuoteDto
{
    [Required] // Idagdag ito para mag-error ang API kung walang text
    public string Text { get; set; } = string.Empty;
    [Required]
    public string Author { get; set; } = string.Empty;
    [Required]
    public string Category { get; set; } = string.Empty;
}