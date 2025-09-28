using Inventra_Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Infrastructure.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; } 
        public DbSet<Warehouse> Warehouses  { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InventoryTransaction>()
                .HasOne(t => t.SourceWarehouse)
                .WithMany(w => w.OutgoingTransactions)
                .HasForeignKey(t => t.SourceWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventoryTransaction>()
               .HasOne(t => t.TargetWarehouse)
               .WithMany(w => w.IncomingTransactions)
               .HasForeignKey(t => t.TargetWarehouseId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .Property(w => w.Price)
                .HasPrecision(18, 4); // 18 digits total, 4 decimal places
        }
    }
}
