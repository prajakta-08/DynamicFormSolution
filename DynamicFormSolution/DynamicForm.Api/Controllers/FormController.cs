using System.Security.Claims;
using DynamicForm.Core.DTOs;
using DynamicForm.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicForm.Api.Controllers;

[ApiController]
[Authorize]
public class FormController : ControllerBase
{
    private readonly IFormService _formService;

    public FormController(IFormService formService)
    {
        _formService = formService;
    }

    /// <summary>Returns the complete dynamic form field configuration.</summary>
    [HttpGet("/api/form-config")]
    [ProducesResponseType(typeof(FormConfigResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFormConfig([FromQuery] string? formName, CancellationToken cancellationToken)
    {
        var config = await _formService.GetFormConfigAsync(formName, cancellationToken);
        if (config == null)
            return NotFound(new { message = "Form configuration not found." });

        return Ok(config);
    }

    /// <summary>Submits form data with server-side validation.</summary>
    [HttpPost("/api/form-submit")]
    [ProducesResponseType(typeof(FormSubmitResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FormSubmitResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitForm([FromBody] FormSubmitRequestDto request, CancellationToken cancellationToken)
    {
        var username = User.FindFirstValue(ClaimTypes.Name);
        var result = await _formService.SubmitFormAsync(request, username, cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
