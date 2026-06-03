using System.Text.Json;
using DynamicForm.Core.DTOs;
using DynamicForm.Core.Enums;
using DynamicForm.Core.Interfaces;
using DynamicForm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DynamicForm.Infrastructure.Services;

public class FormService : IFormService
{
    private readonly ApplicationDbContext _db;

    public FormService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<FormConfigResponseDto?> GetFormConfigAsync(string? formName = null, CancellationToken cancellationToken = default)
    {
        formName ??= "claim-details";

        var form = await _db.FormDefinitions
            .AsNoTracking()
            .Include(f => f.Fields.OrderBy(x => x.DisplayOrder))
            .ThenInclude(f => f.Options.OrderBy(o => o.DisplayOrder))
            .Where(f => f.IsActive && f.Name == formName)
            .OrderByDescending(f => f.Version)
            .FirstOrDefaultAsync(cancellationToken);

        if (form == null)
            return null;

        return new FormConfigResponseDto
        {
            FormId = form.Id,
            FormName = form.Name,
            DisplayTitle = form.DisplayTitle,
            Version = form.Version,
            Fields = form.Fields.Select(f => new FormFieldConfigDto
            {
                FieldKey = f.FieldKey,
                Label = f.Label,
                InputType = f.InputType.ToString().ToLowerInvariant(),
                IsRequired = f.IsRequired,
                DefaultValue = f.DefaultValue,
                Placeholder = f.Placeholder,
                DisplayOrder = f.DisplayOrder,
                ColumnSpan = f.ColumnSpan,
                SectionTitle = f.SectionTitle,
                Validation = FormValidationService.MapRules(f),
                Options = f.Options.Select(o => new FieldOptionDto
                {
                    Value = o.Value,
                    Label = o.Label
                }).ToList()
            }).ToList()
        };
    }

    public async Task<FormSubmitResponseDto> SubmitFormAsync(
        FormSubmitRequestDto request,
        string? username,
        CancellationToken cancellationToken = default)
    {
        var form = await ResolveFormAsync(request, cancellationToken);
        if (form == null)
        {
            return new FormSubmitResponseDto
            {
                Success = false,
                Message = "Form definition not found.",
                Errors = new Dictionary<string, string[]>
                {
                    ["form"] = new[] { "Invalid form id or name." }
                }
            };
        }

        var fields = await _db.FormFields
            .AsNoTracking()
            .Include(f => f.Options)
            .Where(f => f.FormDefinitionId == form.Id)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync(cancellationToken);

        var errors = FormValidationService.ValidateSubmission(fields, request.Values);
        if (errors.Count > 0)
        {
            return new FormSubmitResponseDto
            {
                Success = false,
                Message = "Validation failed.",
                Errors = errors
            };
        }

        var submission = new Core.Entities.FormSubmission
        {
            FormDefinitionId = form.Id,
            SubmittedDataJson = JsonSerializer.Serialize(request.Values),
            SubmittedBy = username,
            SubmittedAt = DateTime.UtcNow,
            IsValid = true
        };

        _db.FormSubmissions.Add(submission);
        await _db.SaveChangesAsync(cancellationToken);

        return new FormSubmitResponseDto
        {
            Success = true,
            Message = "Form submitted successfully.",
            SubmissionId = submission.Id
        };
    }

    private async Task<Core.Entities.FormDefinition?> ResolveFormAsync(
        FormSubmitRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.FormId.HasValue)
        {
            return await _db.FormDefinitions
                .FirstOrDefaultAsync(f => f.Id == request.FormId && f.IsActive, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(request.FormName))
        {
            return await _db.FormDefinitions
                .Where(f => f.IsActive && f.Name == request.FormName)
                .OrderByDescending(f => f.Version)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return await _db.FormDefinitions
            .Where(f => f.IsActive && f.Name == "claim-details")
            .OrderByDescending(f => f.Version)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
