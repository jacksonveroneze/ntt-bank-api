namespace NttBankApi.Infrastructure.Security;

public static class AuthorizationPolicies
{
    public const string JwtAccess = "JwtAccess";

    public const string Policy = "Policy";

    public const string CustomersRead = "CustomersRead";

    public const string CustomersDelete = "CustomersDelete";

    public const string AccountsRead = "AccountsRead";

    public const string BranchesRead = "BranchesRead";

    public const string CardsRead = "CardsRead";

    public const string TransactionsRead = "TransactionsRead";

    public const string CardTransactionsRead = "CardTransactionsRead";
}
