using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    private const string Schema = "bank_schema";

    private const int NameMaxLength = 100;

    private const int GenderMaxLength = 10;

    private const int LocationMaxLength = 50;

    private const int PhoneMaxLength = 15;

    private const int EmailMaxLength = 100;

    private const int OccupationMaxLength = 50;

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("customers", Schema);

        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.Id)
            .HasColumnName("customer_id")
            .ValueGeneratedNever();

        builder.Property(customer => customer.Name)
            .HasMaxLength(NameMaxLength);

        builder.Property(customer => customer.Gender)
            .HasConversion<string>()
            .HasMaxLength(GenderMaxLength);

        builder.Property(customer => customer.DateOfBirth);

        builder.Property(customer => customer.City)
            .HasMaxLength(LocationMaxLength);

        builder.Property(customer => customer.State)
            .HasMaxLength(LocationMaxLength);

        builder.Property(customer => customer.Phone)
            .HasMaxLength(PhoneMaxLength);

        builder.Property(customer => customer.Email)
            .HasConversion(
                email => email == null ? null : email.Value,
                value => value == null ? null : ToEmail(value))
            .HasMaxLength(EmailMaxLength);

        builder.Property(customer => customer.Occupation)
            .HasMaxLength(OccupationMaxLength);

        builder.Property(customer => customer.AnnualIncome)
            .HasPrecision(14, 2);

        builder.Property(customer => customer.JoinDate);

        builder.Property(customer => customer.CreditScore);
    }

    private static Email ToEmail(string value)
    {
        return Email.Create(value).Value
            ?? throw new InvalidOperationException("The stored email is invalid.");
    }
}
