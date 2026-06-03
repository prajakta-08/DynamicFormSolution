namespace DynamicForm.Core.Models;

public class ValidationRules
{
    public bool Required { get; set; }
    public int? MaxLength { get; set; }
    public int? MinLength { get; set; }
    public bool Numeric { get; set; }
    public string? Regex { get; set; }
    public string? RegexMessage { get; set; }
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
}
