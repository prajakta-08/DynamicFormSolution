using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DynamicForm.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FormDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormDefinitionId = table.Column<int>(type: "int", nullable: false),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    InputType = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ColumnSpan = table.Column<int>(type: "int", nullable: false),
                    SectionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidationRulesJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormFields_FormDefinitions_FormDefinitionId",
                        column: x => x.FormDefinitionId,
                        principalTable: "FormDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormDefinitionId = table.Column<int>(type: "int", nullable: false),
                    SubmittedDataJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmittedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissions_FormDefinitions_FormDefinitionId",
                        column: x => x.FormDefinitionId,
                        principalTable: "FormDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FieldOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormFieldId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldOptions_FormFields_FormFieldId",
                        column: x => x.FormFieldId,
                        principalTable: "FormFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "FormDefinitions",
                columns: new[] { "Id", "CreatedAt", "DisplayTitle", "IsActive", "Name", "UpdatedAt", "Version" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "CLAIM DETAILS", true, "claim-details", null, 1 });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "ColumnSpan", "DefaultValue", "DisplayOrder", "FieldKey", "FormDefinitionId", "InputType", "IsRequired", "Label", "Placeholder", "SectionTitle", "ValidationRulesJson" },
                values: new object[,]
                {
                    { 1, 1, "IMG-2024-0042", 1, "imageNo", 1, 0, true, "Image No", "Enter Image No", "CLAIM DETAILS", "{\"required\":true,\"maxLength\":50}" },
                    { 2, 1, null, 2, "taxId", 1, 0, true, "Tax ID", "Enter Tax ID", null, "{\"required\":true,\"maxLength\":20,\"regex\":\"^[A-Z0-9\\\\-]\\u002B$\",\"regexMessage\":\"Tax ID must be alphanumeric\"}" },
                    { 3, 1, "Non PAR", 3, "providerType", 1, 2, true, "Provider Type", null, null, "{\"required\":true}" },
                    { 4, 1, "Karnataka", 4, "state", 1, 2, false, "State", null, null, null },
                    { 5, 2, null, 5, "remarks", 1, 1, false, "Remarks", "Optional notes…", null, "{\"maxLength\":500}" },
                    { 6, 1, "Complete", 6, "outcome", 1, 2, true, "Outcome", null, null, "{\"required\":true}" },
                    { 7, 1, null, 7, "assignedTo", 1, 0, false, "Assigned To", "Select user", null, null }
                });

            migrationBuilder.InsertData(
                table: "FieldOptions",
                columns: new[] { "Id", "DisplayOrder", "FormFieldId", "Label", "Value" },
                values: new object[,]
                {
                    { 1, 1, 3, "Non PAR", "Non PAR" },
                    { 2, 2, 3, "PAR", "PAR" },
                    { 3, 1, 4, "Karnataka", "Karnataka" },
                    { 4, 2, 4, "Maharashtra", "Maharashtra" },
                    { 5, 3, 4, "Tamil Nadu", "Tamil Nadu" },
                    { 6, 4, 4, "Kerala", "Kerala" },
                    { 7, 1, 6, "Complete", "Complete" },
                    { 8, 2, 6, "Pending", "Pending" },
                    { 9, 3, 6, "Rejected", "Rejected" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FieldOptions_FormFieldId",
                table: "FieldOptions",
                column: "FormFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FormDefinitions_Name_Version",
                table: "FormDefinitions",
                columns: new[] { "Name", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormFields_FormDefinitionId_FieldKey",
                table: "FormFields",
                columns: new[] { "FormDefinitionId", "FieldKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissions_FormDefinitionId",
                table: "FormSubmissions",
                column: "FormDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FieldOptions");

            migrationBuilder.DropTable(
                name: "FormSubmissions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "FormFields");

            migrationBuilder.DropTable(
                name: "FormDefinitions");
        }
    }
}
