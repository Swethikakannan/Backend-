using Microsoft.EntityFrameworkCore;
using MaverickBank.Model.Entities;

namespace MaverickBank.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ DbSets for all tables
        public DbSet<UserMaster> UserMasters { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<BranchMaster> BranchMasters { get; set; }
        public DbSet<AccountTypeMaster> AccountTypeMasters { get; set; }
        public DbSet<LoanTypeMaster> LoanTypeMasters { get; set; }
        public DbSet<RoleMaster> RoleMasters { get; set; }
        public DbSet<TransactionTypeMaster> TransactionTypeMasters { get; set; }
        public DbSet<GenderMaster> GenderMasters { get; set; }
        public DbSet<StatusMaster> StatusMasters { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public object TransactionTypes { get; set; }
        public object AccountTypeId { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoleMaster>().HasData(
       new RoleMaster { RoleId = 1, RoleName = "Admin" },
       new RoleMaster { RoleId = 2, RoleName = "Customer" },
       new RoleMaster { RoleId = 3, RoleName = "Employee" }
   );
       modelBuilder.Entity<GenderMaster>().HasData(
       new GenderMaster { GenderId = 1, Gender = "Male" },
       new GenderMaster { GenderId = 2, Gender = "Female" },
       new GenderMaster { GenderId = 3, Gender = "Others" }
   );
            modelBuilder.Entity<StatusMaster>().HasData(
            new StatusMaster { StatusId = 1, StatusName = "Pending" },
            new StatusMaster { StatusId = 2, StatusName = "Approved" },
            new StatusMaster { StatusId = 3, StatusName = "Rejected" },
            new StatusMaster { StatusId = 4, StatusName = "Closed" }
        );
            modelBuilder.Entity<AccountTypeMaster>().HasData(
    new AccountTypeMaster { AccountTypeId = 1, AccountTypeName = "Savings" },
    new AccountTypeMaster { AccountTypeId = 2, AccountTypeName = "Current" },
    new AccountTypeMaster { AccountTypeId = 3, AccountTypeName = "Salary" },
    new AccountTypeMaster { AccountTypeId = 4, AccountTypeName = "Fixed Deposit" }
);

            modelBuilder.Entity<BranchMaster>().HasData(
    new BranchMaster
    {
        BranchId = 1,
        BranchName = "Main Branch",
        IfscCode = "MAIN000001",
        Location = "Coimbatore"
    },
    new BranchMaster
    {
        BranchId = 2,
        BranchName = "West Branch",
        IfscCode = "WEST000002",
        Location = "Chennai"
    },
    new BranchMaster
    {
        BranchId = 3,
        BranchName = "TimesSquare",
        IfscCode = "EAST000003",
        Location = "NewYork"
    }
);

            modelBuilder.Entity<TransactionTypeMaster>().HasData(
 new TransactionTypeMaster { TransactionTypeId = 1, TransactionTypeName = "Deposit" },
 new TransactionTypeMaster { TransactionTypeId = 2, TransactionTypeName = "Withdrawal" },
 new TransactionTypeMaster { TransactionTypeId = 3, TransactionTypeName = "Transfer" }
 );
            modelBuilder.Entity<LoanTypeMaster>().HasData(
    new LoanTypeMaster
    {
        LoanTypeId = 1,
        LoanTypeName = "Home Loan",
        InterestRate = 8.5m,
        MaxTenureMonths = 240
    },
    new LoanTypeMaster
    {
        LoanTypeId = 2,
        LoanTypeName = "Education Loan",
        InterestRate = 6.9m,
        MaxTenureMonths = 120
    },
    new LoanTypeMaster
    {
        LoanTypeId = 3,
        LoanTypeName = "Personal Loan",
        InterestRate = 11.5m,
        MaxTenureMonths = 60
    }
);

            // ✅ Avoid multiple cascade paths on Loan ↔ LoanApplication
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.LoanApplication)
                .WithMany()
                .HasForeignKey(l => l.LoanAppId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ prevents cascade conflict

            // Optional: Apply restriction on Loan ↔ StatusMaster
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Status)
                .WithMany(s => s.Loans)
                .HasForeignKey(l => l.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional: Apply restriction on Loan ↔ Account
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Account)
                .WithMany()
                .HasForeignKey(l => l.AccountId)
                .OnDelete(DeleteBehavior.Cascade); // You can choose Restrict here too

            // Fix similar mapping in LoanApplication ↔ Status
            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.Status)
                .WithMany(sm => sm.LoanApplications)
                .HasForeignKey(la => la.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional: Account ↔ StatusMaster
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Status)
                .WithMany(sm => sm.Accounts)
                .HasForeignKey(a => a.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
