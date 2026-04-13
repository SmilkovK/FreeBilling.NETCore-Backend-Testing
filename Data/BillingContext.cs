using FreeBilling_PluralSight._10_.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreeBilling_PluralSight._10_.Data
{
    public class BillingContext : DbContext
    {
        public BillingContext(DbContextOptions<BillingContext> options)
        : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Adress> Adresses { get; set; }
        public DbSet<TimeBill> TimeBills { get; set; }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Adress>()
                .HasData(new Adress
                {
                    Id = 1,
                    AdressLine1 = "123 Main St",
                    City = "Anytown",
                    StateProvince = "CA",
                    PostalCode = "12345"
                },
                new Adress
                {
                    Id = 2,
                    AdressLine1 = "456 Elm St",
                    City = "Othertown",
                    StateProvince = "NY",
                    PostalCode = "67890"
                });
            modelBuilder.Entity<Customer>()
                .HasData(new Customer
                {
                    Id = 1,
                    CompanyName = "Acme Corporation",
                    Contact = "John Doe",
                    Phone = "555-1234",
                    AdressId = 1
                },
                new Customer
                {
                    Id = 2,
                    CompanyName = "Globex Corporation",
                    Contact = "Jane Smith",
                    Phone = "555-5678",
                    AdressId = 2
                });
             modelBuilder.Entity<Employee>()
                .HasData(new Employee
                {
                    Id = 1,
                    Name = "Alice",
                    BillingRate = 220f,
                    ImageUrl = "/img/mary.png",
                    Email = "mary@freebill.com"
                },
                new Employee
                {
                    Id = 2,
                    Name = "Bob",
                    BillingRate = 85f,
                    ImageUrl = "/img/bob.png",
                    Email = "bob@freebill.com"
                },
                new Employee
                {
                    Id = 3,
                    Name = "Charlie",
                    BillingRate = 150f,
                    ImageUrl = "/img/charlie.png",
                    Email = "charlie@freebil.com"
                },
                new Employee
                {
                    Id = 4,
                    Name = "Lola",
                    BillingRate = 175f,
                    ImageUrl = "/img/lola.png",
                    Email = "lola@freebil.com"
                });
        }
    }
}
