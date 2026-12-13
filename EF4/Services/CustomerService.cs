using EF4.Data;
using EF4.Models;
using EF4.UI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF4.Services
{
    public static class CustomerService
    {
        public static async Task AddCustomerAsync(BankDbContext context)
        {
            Console.WriteLine("\n--- Add a new  Customer ---");
            string fullName = ConsoleInputHelper.ReadNonEmptyString("Enter Full Name: ");
            string nationalId = ConsoleInputHelper.ReadNonEmptyString("Enter National ID: ");
            DateTime dateOfBirth = ConsoleInputHelper.ReadDate("Enter Date of Birth (yyyy-MM-dd): ");
            string email = ConsoleInputHelper.ReadEmail("Enter Email: ");
            string phone = ConsoleInputHelper.ReadNonEmptyString("Enter Phone Number: ");
            string address = ConsoleInputHelper.ReadNonEmptyString("Enter Address: ");
            CustomerType customerType = ConsoleInputHelper.ReadEnum<CustomerType>("Enter Customer Type (Individual/Corporate): ");

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            Console.WriteLine($"Customer added successfully! Assigned Customer ID: {customer.Id}");

        }
        public static async Task ListCustomersWithAccountsAsync(BankDbContext context)
        {
            var customers = await context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                .AsNoTracking()
                .ToListAsync();

            ConsoleUiHelper.PrintCustomers(customers);
        }
    }
}
