namespace NttBankApi.Infrastructure.Security;

public static class AuthorizationScopes
{
    public const string PolicyRead = "policy.read";

    public const string CustomersRead = "customers.read";

    public const string CustomersDelete = "customers.delete";

    public const string AccountsRead = "accounts.read";

    public const string BranchesRead = "branches.read";

    public const string CardsRead = "cards.read";

    public const string TransactionsRead = "transactions.read";

    public const string CardTransactionsRead = "card_transactions.read";
}
