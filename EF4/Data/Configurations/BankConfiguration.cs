using EF4.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF4.Data.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code)
                .HasMaxLength(20);

            builder.Property(b => b.Name)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(b => b.Address)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(b => b.PhoneNumber)
                .HasMaxLength(25)
                .IsRequired();

           
            builder.HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasData(
                new Branch
                {
                    Code = "BR-01",
                    Name = "Main Branch",
                    Address = "12 El-Galaa St, Tanta",
                    PhoneNumber = "+20403331111",
                    ManagerId = 1
                },
                new Branch
                {
                    Code = "BR-02",
                    Name = "Downtown Branch",
                    Address = "45 El-Bahr St, Tanta",
                    PhoneNumber = "+20403332222",
                    ManagerId = 2
                }
            );
        }
    }
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(m => m.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(m => m.PhoneNumber)
                .HasMaxLength(25)
                .IsRequired();

          
            builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Karim Hassan",
                    Email = "karim.hassan@bank.example.com",
                    PhoneNumber = "+201001112233",
                    HireDate = new DateTime(2022, 3, 15)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Nadia Mansour",
                    Email = "nadia.mansour@bank.example.com",
                    PhoneNumber = "+201004445566",
                    HireDate = new DateTime(2023, 7, 1)
                }
            );
        }
    }
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber)
                .HasMaxLength(30);

            builder.Property(a => a.CurrentBalance)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.AccountType)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.OpeningDate)
                .HasColumnName("OpeningDate");

            
            builder.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(c => c.NationalId)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(c => c.Address)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.PhoneNumber)
                .HasMaxLength(25)
                .IsRequired();

            builder.Property(c => c.CustomerType)
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    }
    public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

            builder.Property(ca => ca.AccountNumber)
                .HasMaxLength(30);

            builder.Property(ca => ca.OwnershipType)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(ca => ca.AccountStatus)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.TransactionNumber);

            builder.Property(t => t.TransactionNumber)
                .HasMaxLength(40);

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(t => t.TransactionType)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(t => t.Note)
                .HasMaxLength(300);

            
            builder.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
