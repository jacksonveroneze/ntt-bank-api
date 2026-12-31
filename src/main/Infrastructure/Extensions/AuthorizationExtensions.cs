using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.Infrastructure.Configurations;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Infrastructure.Extensions;

[ExcludeFromCodeCoverage]
public static class AuthorizationExtensions
{
    public static IServiceCollection AddAppAuthorization(
        this IServiceCollection services,
        AppConfiguration appConfiguration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(appConfiguration);

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.JwtAccess, AddJwtRequirements);

            options.AddPolicy(AuthorizationPolicies.Policy, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.PolicyRead);
            });

            options.AddPolicy(AuthorizationPolicies.CustomersRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.CustomersRead);
            });

            options.AddPolicy(AuthorizationPolicies.AccountsRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.AccountsRead);
            });

            options.AddPolicy(AuthorizationPolicies.BranchesRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.BranchesRead);
            });

            options.AddPolicy(AuthorizationPolicies.CardsRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.CardsRead);
            });

            options.AddPolicy(AuthorizationPolicies.TransactionsRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.TransactionsRead);
            });

            options.AddPolicy(AuthorizationPolicies.CardTransactionsRead, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.CardTransactionsRead);
            });

            options.AddPolicy(AuthorizationPolicies.CustomersDelete, policy =>
            {
                AddJwtScopeRequirements(policy, AuthorizationScopes.CustomersDelete);
            });
        });

        return services;

        static void AddJwtRequirements(AuthorizationPolicyBuilder policy)
        {
            policy.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            policy.RequireAuthenticatedUser();
        }

        static void AddJwtScopeRequirements(
            AuthorizationPolicyBuilder policy,
            string requiredScope)
        {
            AddJwtRequirements(policy);
            policy.RequireAssertion(context =>
                HasScope(context.User, requiredScope, "scope", "scp"));
        }

        static bool HasScope(
            ClaimsPrincipal user,
            string requiredScope,
            params string[] claimTypes)
        {
            var scopeClaims = claimTypes
                .SelectMany(user.FindAll)
                .SelectMany(claim => claim.Value.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            return scopeClaims.Contains(requiredScope, StringComparer.Ordinal);
        }
    }
}
