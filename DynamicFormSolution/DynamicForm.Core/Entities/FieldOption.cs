namespace DynamicForm.Core.Entities;

public class FieldOption
{
    public int Id { get; set; }
    public int FormFieldId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public FormField FormField { get; set; } = null!;
}
