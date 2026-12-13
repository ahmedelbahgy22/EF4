using EF4.Data;
using EF4.Services;
using EF4.UI;

namespace EF4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            BankDbContext context = new BankDbContext();

            while(true)
            {
                ConsoleUiHelper.ShowMenu();
                string? choice = Console.ReadLine()?.Trim();
                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number from the menu.");
                    ConsoleUiHelper.Pause();
                    continue;
                }

                try
                {
                    switch (option)
                    {
                        case 1:
                            await CustomerService.AddCustomerAsync(context);
                            break;
                        case 2:
                            await AccountService.OpenAccountForCustomerAsync(context);
                            break;
                        case 3:
                            await AccountService.UpdateAccountStatusAsync(context);
                            break;
                        case 4:
                            await AccountService.RemoveAccountFromCustomerAsync(context);
                            break;
                        case 5:
                            await CustomerService.ListCustomersWithAccountsAsync(context);
                            break;
                        case 0:
                            Console.WriteLine("Closing connection and exiting...");
                            await context.DisposeAsync();
                            return;
                        default:
                            Console.WriteLine("Option out of range. Please choose between 0 and 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred while processing your request: {ex.Message}");
                }

                ConsoleUiHelper.Pause();
            }
        }
    }
}
