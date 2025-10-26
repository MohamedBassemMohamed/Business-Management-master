using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stationery_Store.Entities
{
    public class Context:DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> Order_Items { get; set; }
        public DbSet<User> Users { get; set; }
     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    base.OnConfiguring(optionsBuilder);

    string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

    // Ensure the folder exists
    if (!Directory.Exists(dataFolder))
    {
        Directory.CreateDirectory(dataFolder);
    }

    string dbPath = Path.Combine(dataFolder, "appdata.db");
    optionsBuilder.UseSqlite($"Data Source={dbPath}");
}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Category>().HasData(
               new Category { ID = 1, Name = "عسل سدر", Description = "عسل طبيعي 100%" },
                new Category { ID = 2, Name = "عسل بردقوش", Description = "عسل طبيعي 100%" },
                new Category { ID = 3, Name = "عسل برسيم", Description = "عسل طبيعي 100%" },
                new Category { ID = 4, Name = "عسل الاساي", Description = "عسل طبيعي 100%" },
                new Category { ID = 5, Name = "عسل ينسون", Description = "عسل طبيعي 100%" }
                );

            modelBuilder.Entity<Product>().HasData(
                        // عسل سدر
                new Product { ID = 1, Name = "عسل سدر", CategoryId = 1, Description = "عسل سدر طبيعي", Price = 80F, Quantity = 50, Size = "ربع كيلو" },
                new Product { ID = 2, Name = "عسل سدر", CategoryId = 1, Description = "عسل سدر طبيعي", Price = 150F, Quantity = 50, Size = "نص كيلو" },
                new Product { ID = 3, Name = "عسل سدر", CategoryId = 1, Description = "عسل سدر طبيعي", Price = 280F, Quantity = 40, Size = "كيلو" },

                // عسل بردقوش
                new Product { ID = 4, Name = "عسل بردقوش", CategoryId = 2, Description = "عسل بردقوش طبيعي", Price = 65F, Quantity = 60, Size = "ربع كيلو" },
                new Product { ID = 5, Name = "عسل بردقوش", CategoryId = 2, Description = "عسل بردقوش طبيعي", Price = 120F, Quantity = 60, Size = "نص كيلو" },
                new Product { ID = 6, Name = "عسل بردقوش", CategoryId = 2, Description = "عسل بردقوش طبيعي", Price = 220F, Quantity = 50, Size = "كيلو" },

                // عسل برسيم
                new Product { ID = 7, Name = "عسل برسيم", CategoryId = 3, Description = "عسل برسيم طبيعي", Price = 55F, Quantity = 80, Size = "ربع كيلو" },
                new Product { ID = 8, Name = "عسل برسيم", CategoryId = 3, Description = "عسل برسيم طبيعي", Price = 100F, Quantity = 80, Size = "نص كيلو" },
                new Product { ID = 9, Name = "عسل برسيم", CategoryId = 3, Description = "عسل برسيم طبيعي", Price = 180F, Quantity = 70, Size = "كيلو" },

                // عسل الاساي
                new Product { ID = 10, Name = "عسل الاساي", CategoryId = 4, Description = "عسل أكاسيا طبيعي", Price = 75F, Quantity = 45, Size = "ربع كيلو" },
                new Product { ID = 11, Name = "عسل الاساي", CategoryId = 4, Description = "عسل أكاسيا طبيعي", Price = 140F, Quantity = 45, Size = "نص كيلو" },
                new Product { ID = 12, Name = "عسل الاساي", CategoryId = 4, Description = "عسل أكاسيا طبيعي", Price = 260F, Quantity = 35, Size = "كيلو" },

                // عسل ينسون
                new Product { ID = 13, Name = "عسل ينسون", CategoryId = 5, Description = "عسل ينسون طبيعي", Price = 60F, Quantity = 55, Size = "ربع كيلو" },
                new Product { ID = 14, Name = "عسل ينسون", CategoryId = 5, Description = "عسل ينسون طبيعي", Price = 110F, Quantity = 55, Size = "نص كيلو" },
                new Product { ID = 15, Name = "عسل ينسون", CategoryId = 5, Description = "عسل ينسون طبيعي", Price = 200F, Quantity = 45, Size = "كيلو" }
            );



            modelBuilder.Entity<User>()
                        .HasIndex(u => u.UserName)
                        .IsUnique();


            modelBuilder.Entity<User>().HasData(
                new User {ID=1,NationalID="12345678912345",Password="123456",Phone="01061748098",UserName="Ahmed",UserRole=Role.Admin },
                new User {ID=2,NationalID="12345678912345",Password="123456",Phone="01061748098",UserName="Khaled",UserRole=Role.User }
                );

            modelBuilder.Entity<Product>()
                        .HasOne(p => p.Category)
                        .WithMany(c => c.Products)
                        .HasForeignKey(p => p.CategoryId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                        .HasOne(o => o.Product)
                        .WithMany(p => p.OrderItems)
                        .HasForeignKey(o => o.ProductId)
                        .OnDelete(DeleteBehavior.SetNull);  // ProductId = null لو المنتج اتحذف


        }
    }
}
