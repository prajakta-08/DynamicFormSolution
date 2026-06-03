using DynamicForm.Core.Entities;
using DynamicForm.Core.Enums;
using DynamicForm.Infrastructure.Services;

namespace DynamicForm.Tests;

public class FormValidationServiceTests
{
    [Fact]
    public void ValidateField_RequiredEmpty_ReturnsError()
    {
        var field = new FormField
        {
            FieldKey = "taxId",
            Label = "Tax ID",
            IsRequired = true,
            InputType = FieldInputType.Text
        };

        var errors = FormValidationService.ValidateField(field, "");

        Assert.Single(errors);
        Assert.Contains("required", errors[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ValidateField_RegexMismatch_ReturnsError()
    {
        var field = new FormField
        {
            FieldKey = "taxId",
            Label = "Tax ID",
            ValidationRulesJson = """{"regex":"^[A-Z0-9\\-]+$","regexMessage":"Invalid format"}"""
        };

        var errors = FormValidationService.ValidateField(field, "bad value!");

        Assert.Single(errors);
        Assert.Equal("Invalid format", errors[0]);
    }

    [Fact]
    public void ValidateField_DropdownInvalidOption_ReturnsError()
    {
        var field = new FormField
        {
            FieldKey = "providerType",
            Label = "Provider Type",
            InputType = FieldInputType.Dropdown,
            Options = new List<FieldOption>
            {
                new() { Value = "PAR", Label = "PAR" },
                new() { Value = "Non PAR", Label = "Non PAR" }
            }
        };

        var errors = FormValidationService.ValidateField(field, "Unknown");

        Assert.Single(errors);
    }
}
