using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Errors;

public static class DomainErrors
{
    public static class AccountError
    {
        public static Error NotFound =>
            Error.Create("Account.NotFound",
                "The account with the specified identifier was not found.");
    }

    public static class BranchError
    {
        public static Error NotFound
        {
            get
            {
                return Error.Create("Branch.NotFound",
                    "The branch with the specified identifier was not found.");
            }
        }
    }

    public static class CardError
    {
        public static Error NotFound =>
            Error.Create("Card.NotFound",
                "The card with the specified identifier was not found.");
    }

    public static class CustomerError
    {
        public static Error NotFound =>
            Error.Create("Customer.NotFound",
                "The customer with the specified identifier was not found.");
    }
}
