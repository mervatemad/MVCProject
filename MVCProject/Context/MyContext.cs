using Microsoft.EntityFrameworkCore;
using MVCProject.Models;

namespace MVCProject.Context
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=DESKTOP-393ETV1\\SQLEXPRESS;Database=MVCProject;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var users = new List<User>
            {
                new User{ UserId=1, UserFirstName="Mervat", UserLastName="Emad"},
                new User{ UserId=2, UserFirstName="Mena", UserLastName="Ali"},
                new User{ UserId=3, UserFirstName="Ahmed", UserLastName="Mohamed"},
            };

            var categories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Electronics", CategoryDescription = "Devices" },
                new Category { CategoryId = 2, CategoryName = "Clothes", CategoryDescription = "Men & Women" },
                new Category { CategoryId = 3, CategoryName = "Books", CategoryDescription = "Educational" },
            };

            var products = new List<Product>
            {
                new Product{ ProductId=1, ProductTitle="Laptop", Price=57000, Quantity=10, ProductDescription="Gaming", CategoryId=1 },
                new Product{ ProductId=2, ProductTitle="T-shirt", Price=2500, Quantity=20, ProductDescription="Men", CategoryId=2 },
                new Product{ ProductId=3, ProductTitle="T-C#", Price=500, Quantity=12, ProductDescription="Educational", CategoryId=3 }, 
            };

            modelBuilder
                .Entity<User>()
                .HasData(users);

            modelBuilder
                .Entity<Category>()
                .HasData(categories);

            modelBuilder
                .Entity<Product>()
                .HasData(products);

            base.OnModelCreating(modelBuilder);
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }

    }
}
