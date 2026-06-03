using DynamicForm.Core.DTOs;

namespace DynamicForm.Core.Interfaces;

public interface IFormService
{
    Task<FormConfigResponseDto?> GetFormConfigAsync(string? formName = null, CancellationToken cancellationToken = default);
    Task<FormSubmitResponseDto> SubmitFormAsync(FormSubmitRequestDto request, string? username, CancellationToken cancellationToken = default);
}
