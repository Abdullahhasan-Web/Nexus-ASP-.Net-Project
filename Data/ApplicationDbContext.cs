using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using Microsoft.EntityFrameworkCore;
using PaymentMethod.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Fix: Prevent multiple cascade paths (disable cascading delete for Order and Customer in Checkout)
            modelBuilder.Entity<Checkout>()
                .HasOne(c => c.Order)
                .WithMany()
                .HasForeignKey(c => c.OrderId)
                .OnDelete(DeleteBehavior.NoAction); // or Restrict

            modelBuilder.Entity<Checkout>()
                .HasOne(c => c.Customer)
                .WithMany()
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.NoAction); // or Restrict

            // Precision fixes for decimal warnings
            modelBuilder.Entity<Plan>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Plan>()
                .Property(p => p.SecurityDeposit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Billing>()
                .Property(b => b.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Billing>()
                .Property(b => b.ServiceTaxPercent)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Billing>()
                .Property(b => b.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<tblCart>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);
        }


        public DbSet<Customer> Customers { get; set; }
        public DbSet<City> Citys { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<RetailShop> RetailShops { get; set; }
        public DbSet<Customer1> customer1s { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Connection> connections { get; set; }
        public DbSet<Billing> billings { get; set; }
        public DbSet<Feedback> feedbacks { get; set; }
        public DbSet<CustomerPlan> customerPlans { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbSet<tblCart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<orderItem> orderItems { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<Checkout> Checkouts { get; set; }
        public DbSet<Contact> Contacts{ get; set; }

    }
}
