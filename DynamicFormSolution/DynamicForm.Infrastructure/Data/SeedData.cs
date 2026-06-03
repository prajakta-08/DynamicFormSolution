using System.Text.Json;
using DynamicForm.Core.Entities;
using DynamicForm.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace DynamicForm.Infrastructure.Data;

public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var formId = 1;
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<FormDefinition>().HasData(new FormDefinition
        {
            Id = formId,
            Name = "claim-details",
            DisplayTitle = "CLAIM DETAILS",
            Version = 1,
            IsActive = true,
            CreatedAt = createdAt
        });

        var fields = new[]
        {
            new FormField
            {
                Id = 1, FormDefinitionId = formId, FieldKey = "imageNo", Label = "Image No",
                InputType = FieldInputType.Text, IsRequired = true, DefaultValue = "IMG-2024-0042",
                DisplayOrder = 1, ColumnSpan = 1, SectionTitle = "CLAIM DETAILS",
                Placeholder = "Enter Image No",
                ValidationRulesJson = JsonSerializer.Serialize(new { required = true, maxLength = 50 })
            },
            new FormField
            {
                Id = 2, FormDefinitionId = formId, FieldKey = "taxId", Label = "Tax ID",
                InputType = FieldInputType.Text, IsRequired = true, DisplayOrder = 2, ColumnSpan = 1,
                Placeholder = "Enter Tax ID",
                ValidationRulesJson = JsonSerializer.Serialize(new { required = true, maxLength = 20, regex = @"^[A-Z0-9\-]+$", regexMessage = "Tax ID must be alphanumeric" })
            },
            new FormField
            {
                Id = 3, FormDefinitionId = formId, FieldKey = "providerType", Label = "Provider Type",
                InputType = FieldInputType.Dropdown, IsRequired = true, DefaultValue = "Non PAR",
                DisplayOrder = 3, ColumnSpan = 1,
                ValidationRulesJson = JsonSerializer.Serialize(new { required = true })
            },
            new FormField
            {
                Id = 4, FormDefinitionId = formId, FieldKey = "state", Label = "State",
                InputType = FieldInputType.Dropdown, IsRequired = false, DefaultValue = "Karnataka",
                DisplayOrder = 4, ColumnSpan = 1
            },
            new FormField
            {
                Id = 5, FormDefinitionId = formId, FieldKey = "remarks", Label = "Remarks",
                InputType = FieldInputType.TextArea, IsRequired = false, DisplayOrder = 5, ColumnSpan = 2,
                Placeholder = "Optional notes…",
                ValidationRulesJson = JsonSerializer.Serialize(new { maxLength = 500 })
            },
            new FormField
            {
                Id = 6, FormDefinitionId = formId, FieldKey = "outcome", Label = "Outcome",
                InputType = FieldInputType.Dropdown, IsRequired = true, DefaultValue = "Complete",
                DisplayOrder = 6, ColumnSpan = 1,
                ValidationRulesJson = JsonSerializer.Serialize(new { required = true })
            },
            new FormField
            {
                Id = 7, FormDefinitionId = formId, FieldKey = "assignedTo", Label = "Assigned To",
                InputType = FieldInputType.Text, IsRequired = false, DisplayOrder = 7, ColumnSpan = 1,
                Placeholder = "Select user"
            }
        };

        modelBuilder.Entity<FormField>().HasData(fields);

        modelBuilder.Entity<FieldOption>().HasData(
            new FieldOption { Id = 1, FormFieldId = 3, Value = "Non PAR", Label = "Non PAR", DisplayOrder = 1 },
            new FieldOption { Id = 2, FormFieldId = 3, Value = "PAR", Label = "PAR", DisplayOrder = 2 },
            new FieldOption { Id = 3, FormFieldId = 4, Value = "Karnataka", Label = "Karnataka", DisplayOrder = 1 },
            new FieldOption { Id = 4, FormFieldId = 4, Value = "Maharashtra", Label = "Maharashtra", DisplayOrder = 2 },
            new FieldOption { Id = 5, FormFieldId = 4, Value = "Tamil Nadu", Label = "Tamil Nadu", DisplayOrder = 3 },
            new FieldOption { Id = 6, FormFieldId = 4, Value = "Kerala", Label = "Kerala", DisplayOrder = 4 },
            new FieldOption { Id = 7, FormFieldId = 6, Value = "Complete", Label = "Complete", DisplayOrder = 1 },
            new FieldOption { Id = 8, FormFieldId = 6, Value = "Pending", Label = "Pending", DisplayOrder = 2 },
            new FieldOption { Id = 9, FormFieldId = 6, Value = "Rejected", Label = "Rejected", DisplayOrder = 3 }
        );

    }
}
