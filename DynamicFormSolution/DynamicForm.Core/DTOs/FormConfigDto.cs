namespace DynamicForm.Core.DTOs;

public class FormConfigResponseDto
{
    public int FormId { get; set; }
    public string FormName { get; set; } = string.Empty;
    public string DisplayTitle { get; set; } = string.Empty;
    public int Version { get; set; }
    public List<FormFieldConfigDto> Fields { get; set; } = new();
}

public class FormFieldConfigDto
{
    public string FieldKey { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string InputType { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public string? Placeholder { get; set; }
    public int DisplayOrder { get; set; }
    public int ColumnSpan { get; set; }
    public string? SectionTitle { get; set; }
    public ValidationRulesDto? Validation { get; set; }
    public List<FieldOptionDto> Options { get; set; } = new();
}

public class ValidationRulesDto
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

public class FieldOptionDto
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
