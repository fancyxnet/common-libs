using Cracker.EfCore;
using Microsoft.EntityFrameworkCore;

namespace A.Demo
{
    public class DemoDbContext : EfCoreDbContextBase
    {
        public DemoDbContext(DbContextOptions options, IServiceProvider serviceProvider) : base(options, serviceProvider)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(x => x.Id).ValueGeneratedNever();
                entity.HasKey(e => new { e.Id, e.CreateTime });
            });
        }

        public DbSet<Order> Order { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = null!;
        public double Amount { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
