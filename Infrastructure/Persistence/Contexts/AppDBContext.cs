using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Contexts
{
    public class AppDBContext:DbContext
    {
        //private readonly IConfiguration _configuration;        
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //var connectionString = _configuration.GetConnectionString("OrdersConnectionString");
            ////check if no connection string 
            //if (string.IsNullOrWhiteSpace(connectionString))
            //{
            //    throw new InvalidOperationException("Connection String is null or empty");
            //}
            //optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(
                p =>
                {
                    p.HasIndex(p => p.Name).IsUnique();
                    p.Property(p => p.Name).IsRequired().HasMaxLength(250);
                    p.Property(p => p.Price).IsRequired();
                    p.Property(p=>p.CategoryId).IsRequired();
                });
            modelBuilder.Entity<Product>(
                e => {
                    e.HasOne(p => p.User)
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                    e.ToTable(
                    p => p.HasCheckConstraint("CK_Products_Price", "Price>0")
                    );
                });
            
            modelBuilder.Entity<OrderItem>(
                item => {
                    item.Property(item => item.Quantity).IsRequired();
                    item.Property(item => item.Price).IsRequired();
                    item.Property(item => item.ProductId).IsRequired();
                    item.HasOne(o => o.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(o => o.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
                    item.ToTable(i => i.HasCheckConstraint("CK_OrderItems_Price", "Price>0"));
                    item.ToTable(i => i.HasCheckConstraint("CK_OrderItems_Quantity", "Quantity>0"));
                }
                );

            modelBuilder.Entity<Order>(
                o =>
                {
                    o.Property(o => o.Total).IsRequired();
                    o.Property(o => o.Address).HasMaxLength(250);
                    o.ToTable(or => or.HasCheckConstraint("CK_Orders_Total", "Total>0"));
                });

            //Unique ,Required and MaxLength(250) for Name
            modelBuilder.Entity<Category>(
                c =>
                {
                    c.HasIndex(c => c.Name).IsUnique();
                    c.Property(c => c.Name).IsRequired().HasMaxLength(250);
                });
            
            modelBuilder.Entity<User>(
                u =>
                {                    
                    u.Property(u => u.FullName).IsRequired().HasMaxLength(250);
                    u.HasIndex(u => u.Email).IsUnique();
                    u.Property(u => u.Email).IsRequired().HasMaxLength(50);
                    u.Property(u => u.PassWordHash).IsRequired().HasMaxLength(500);                   
                    u.Property(u => u.Role).IsRequired().HasMaxLength(50).HasConversion<string>();

                }
            );

            modelBuilder.Entity<Category>()
                .Property(c => c.IsDeleted).HasDefaultValueSql("0", "DF_Categories_IsDeleted");
            modelBuilder.Entity<Product>()
                .Property(p => p.IsDeleted).HasDefaultValueSql("0", "DF_Products_IsDeleted");
            modelBuilder.Entity<User>()
                .Property(u => u.IsDeleted).HasDefaultValueSql("0", "DF_Users_IsDeleted");
            modelBuilder.Entity<Order>()
                .Property(o => o.IsDeleted).HasDefaultValueSql("0", "DF_Orders_IsDeleted");

            //modelBuilder.Entity<User>(  )                             
            //        .HasData     (new User { })  ;         
        }
    }
    
}
