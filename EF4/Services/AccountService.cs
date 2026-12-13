using EF4.Data;
using EF4.Models;
using EF4.UI;
using Microsoft.EntityFrameworkCore;

namespace EF4.Services
{
    public static class AccountService
    {
        public static async Task OpenAccountForCustomerAsync(BankDbContext context)
        {
            Console.WriteLine("\n--- Open a new Account for a Customer ---");
            string accountNumber = ConsoleInputHelper.ReadNonEmptyString("Account Number: ");
            string accountType = ConsoleInputHelper.ReadNonEmptyString("Account Type (e.g., Savings, Current): ");
            string branchCode = ConsoleInputHelper.ReadNonEmptyString("Branch Code: ");
            int customerId = ConsoleInputHelper.ReadInt("Customer ID: ");
            OwnershipType ownershipRole = ConsoleInputHelper.ReadEnum<OwnershipType>("Ownership Role (Primary / CoHolder): ");

            var customer = await context.Customers.FindAsync(customerId);
            if(customer == null)
            {
                Console.WriteLine($"Customer with ID {customerId} not found.");
                return;
            }

            var branch = await context.Branches.FindAsync(branchCode);
            if (branch == null)
            {
                Console.WriteLine($"Branch with code {branchCode} not found.");
                return;
            }

            var existingAccount = await context.Accounts.FindAsync(accountNumber);
            if(existingAccount == null)
            {
                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.UtcNow,
                    BranchCode = branch.Code
                };
                context.Accounts.Add(account);
            }

            bool alreadyLinked = await context.CustomerAccounts
                .AnyAsync(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
            if (alreadyLinked)
            {
                Console.WriteLine($"Customer with ID {customerId} is already linked to account {accountNumber}.");
                return;
            }
            var customerAccount = new CustomerAccount
            {
                CustomerId = customer.Id,
                AccountNumber = accountNumber,
                OwnershipStartDate = DateTime.UtcNow,
                OwnershipType = ownershipRole,
                AccountStatus = AccountStatus.Active
            };
            context.CustomerAccounts.Add(customerAccount);


            await context.SaveChangesAsync();
            Console.WriteLine($"Account status become {customerAccount.AccountStatus}.");

        }
        public static async Task UpdateAccountStatusAsync(BankDbContext context)
        {
            Console.WriteLine("\n--- Update Account Status ---");

            string accountNumber = ConsoleInputHelper.ReadNonEmptyString("Account Number: ");
            int customerId = ConsoleInputHelper.ReadInt("Customer ID: ");

            var customerAccount = await context.CustomerAccounts
                .FirstOrDefaultAsync(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (customerAccount is null)
            {
                Console.WriteLine($"No link found for Customer ID {customerId} and Account '{accountNumber}'.");
                return;
            }

            AccountStatus previousStatus = customerAccount.AccountStatus;
            customerAccount.AccountStatus = previousStatus == AccountStatus.Active
                ? AccountStatus.Inactive
                : AccountStatus.Active;

            await context.SaveChangesAsync();

            Console.WriteLine($"Account status toggled from {previousStatus} to {customerAccount.AccountStatus}.");
        }
        public static async Task RemoveAccountFromCustomerAsync(BankDbContext context)
        {
            Console.WriteLine("\n--- Remove an Account from a Customer ---");

            string accountNumber = ConsoleInputHelper.ReadNonEmptyString("Account Number: ");
            int customerId = ConsoleInputHelper.ReadInt("Customer ID: ");

            var customerAccount = await context.CustomerAccounts
                .FirstOrDefaultAsync(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (customerAccount is null)
            {
                Console.WriteLine($"No CustomerAccount record found for Customer ID {customerId} and Account '{accountNumber}'.");
                return;
            }

            context.CustomerAccounts.Remove(customerAccount);
            await context.SaveChangesAsync();

            Console.WriteLine($"Removed Account '{accountNumber}' from Customer ID {customerId}.");
        }
    }
}
