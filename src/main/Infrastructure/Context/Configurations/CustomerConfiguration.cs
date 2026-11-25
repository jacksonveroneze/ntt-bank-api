using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    private const int NameMaxLength = 256;

    private const int EmailMaxLength = 100;

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("customers");

        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.Id)
            .ValueGeneratedOnAdd();

        builder.Property(customer => customer.Name)
            .HasMaxLength(NameMaxLength)
            .IsRequired();

        builder.Property(customer => customer.Email)
            .HasConversion(email => email.Value, value => ToEmail(value))
            .HasMaxLength(EmailMaxLength)
            .IsRequired();

        builder.Property(customer => customer.City)
            .IsRequired();

        builder.Property(customer => customer.State)
            .IsRequired();

        builder.Property(customer => customer.JoinDate)
            .IsRequired();

        builder.Property(customer => customer.CreatedAt)
            .IsRequired();

        builder.Property(customer => customer.Gender)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(customer => customer.Status)
            .HasConversion<string>()
            .IsRequired();
    }

    private static Email ToEmail(string value)
    {
        return Email.Create(value).Value
            ?? throw new InvalidOperationException("The stored email is invalid.");
    }
}
