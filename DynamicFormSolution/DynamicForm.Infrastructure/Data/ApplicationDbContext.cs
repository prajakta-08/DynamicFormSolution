using DynamicForm.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicForm.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<FormDefinition> FormDefinitions => Set<FormDefinition>();
    public DbSet<FormField> FormFields => Set<FormField>();
    public DbSet<FieldOption> FieldOptions => Set<FieldOption>();
    public DbSet<FormSubmission> FormSubmissions => Set<FormSubmission>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FormDefinition>(e =>
        {
            e.HasIndex(x => new { x.Name, x.Version }).IsUnique();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.DisplayTitle).HasMaxLength(200);
        });

        modelBuilder.Entity<FormField>(e =>
        {
            e.HasIndex(x => new { x.FormDefinitionId, x.FieldKey }).IsUnique();
            e.Property(x => x.FieldKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.FormDefinition).WithMany(f => f.Fields).HasForeignKey(x => x.FormDefinitionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FieldOption>(e =>
        {
            e.Property(x => x.Value).HasMaxLength(200).IsRequired();
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.FormField).WithMany(f => f.Options).HasForeignKey(x => x.FormFieldId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FormSubmission>(e =>
        {
            e.HasOne(x => x.FormDefinition).WithMany(f => f.Submissions).HasForeignKey(x => x.FormDefinitionId);
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256);
        });

        SeedData.Apply(modelBuilder);
    }
}
