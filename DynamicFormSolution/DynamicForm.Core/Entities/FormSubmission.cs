namespace DynamicForm.Core.Entities;

public class FormSubmission
{
    public int Id { get; set; }
    public int FormDefinitionId { get; set; }
    public string SubmittedDataJson { get; set; } = "{}";
    public string? SubmittedBy { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsValid { get; set; }

    public FormDefinition FormDefinition { get; set; } = null!;
}
