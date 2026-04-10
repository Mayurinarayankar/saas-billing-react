using Microsoft.EntityFrameworkCore;
using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }  
        public DbSet<Invoice> Invoices { get; set; }
    }
}
#pragma warning restore format