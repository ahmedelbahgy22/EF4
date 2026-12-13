using EF4.Models;

namespace EF4.UI
{
    public static class ConsoleUiHelper
    {
        public static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== BANKING SYSTEM MENU ===");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
            Console.Write("\nSelect an option: ");
        }

        public static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey(intercept: true);
        }

        public static void PrintCustomers(IEnumerable<Customer> customers)
        {
            Console.WriteLine("\n--- All Customers & Accounts ---");

            var customerList = customers.ToList();
            if (customerList.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var customer in customerList)
            {
                Console.WriteLine(
                    $"\n[ID: {customer.Id}] {customer.FullName} | Type: {customer.CustomerType} | National ID: {customer.NationalId}");
                Console.WriteLine($"    Email: {customer.Email} | Phone: {customer.PhoneNumber} | Address: {customer.Address}");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("    Accounts: None");
                }
                else
                {
                    Console.WriteLine("    Accounts:");
                    foreach (var ca in customer.CustomerAccounts)
                    {
                        Console.WriteLine(
                            $"      - Acc#: {ca.AccountNumber} | Type: {ca.Account.AccountType} | " +
                            $"Balance: {ca.Account.CurrentBalance:C} | Role: {ca.OwnershipType} | " +
                            $"Status: {ca.AccountStatus} | Since: {ca.OwnershipStartDate:yyyy-MM-dd}");
                    }
                }
            }
        }
    }
}
