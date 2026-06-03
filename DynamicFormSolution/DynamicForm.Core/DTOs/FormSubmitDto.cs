namespace DynamicForm.Core.DTOs;

public class FormSubmitRequestDto
{
    public int? FormId { get; set; }
    public string? FormName { get; set; }
    public Dictionary<string, object?> Values { get; set; } = new();
}

public class FormSubmitResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? SubmissionId { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}

public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = string.Empty;
}
