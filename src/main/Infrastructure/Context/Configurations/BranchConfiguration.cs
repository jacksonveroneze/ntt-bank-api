using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Branches;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    private const string Schema = "bank_schema";

    private const int BranchNameMaxLength = 100;

    private const int LocationMaxLength = 50;

    private const int IfscCodeMaxLength = 20;

    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("branches", Schema);

        builder.HasKey(branch => branch.Id);

        builder.Property(branch => branch.Id)
            .HasColumnName("branch_id")
            .ValueGeneratedNever();

        builder.Property(branch => branch.BranchName)
            .HasMaxLength(BranchNameMaxLength);

        builder.Property(branch => branch.City)
            .HasMaxLength(LocationMaxLength);

        builder.Property(branch => branch.State)
            .HasMaxLength(LocationMaxLength);

        builder.Property(branch => branch.OpenedDate);

        builder.Property(branch => branch.IfscCode)
            .HasMaxLength(IfscCodeMaxLength);
    }
}
