using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ProductManager.Server.Models
{
    [Table(nameof(Product))]
    public class Product
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string ProductNumber { get; set; }

        public string Color { get; set; }

        [Required]
        public decimal StandardCost { get; set; }

        [Required]
        public decimal ListPrice { get; set; }

        [Required]
        public int Size { get; set; }

        [Required]
        public decimal Weight { get; set; }

        [ForeignKey(nameof(ProductCategory.ProductCategoryID))]
        public int ProductCategoryID { get; set; }

        public ProductCategory? ProductCategory { get; set; }
    }
    [Table(nameof(ProductCategory))]
    public class ProductCategory
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductCategoryID { get; set; }

        [Required, NotNull]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
    public class ProductsAPIContext : DbContext
    {
        public ProductsAPIContext(DbContextOptions<ProductsAPIContext> options)
            : base(options)
        {
        }

        public DbSet<ProductCategory> ProductCategory { get; set; } = default!;
        public DbSet<Product> Product { get; set; } = default!;

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ProductsDBContext1;Trusted_Connection=True");

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductCategory>().HasData(new ProductCategory[]
            {
                new ProductCategory
                {
                    ProductCategoryID = 1,
                    Name = "Bikes"
                },
                new ProductCategory
                {
                    ProductCategoryID = 2,
                    Name = "Components"
                },
                new ProductCategory
                {
                    ProductCategoryID = 3,
                    Name = "Clothing"
                },
                new ProductCategory
                {
                    ProductCategoryID = 4,
                    Name = "Accessories"
                },
                new ProductCategory
                {
                    ProductCategoryID = 5,
                    Name = "Mountain Bikes"
                }
            });

            modelBuilder.Entity<Product>().HasData(new Product[]
            {
                new Product
                {
                    ProductID = 1,
                    Name = "LL Road Frame - Red, 44",
                    ProductNumber = "FR-R38R-44",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 44,
                    Weight = 1052.33M,
                    ProductCategoryID = 2
                },
                new Product
                {
                    ProductID = 2,
                    Name = "LL Road Frame - Red, 48",
                    ProductNumber = "FR-R38R-48",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 48,
                    Weight = 1070.47M,
                    ProductCategoryID = 2
                },
                new Product
                {
                    ProductID = 3,
                    Name = "LL Road Frame - Red, 52",
                    ProductNumber = "FR-R38R-52",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 52,
                    Weight = 1088.62M,
                    ProductCategoryID = 2
                },
                new Product
                {
                    ProductID = 4,
                    Name = "LL Road Frame - Red, 58",
                    ProductNumber = "FR-R38R-58",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 58,
                    Weight = 1115.83M,
                    ProductCategoryID = 3
                },
                new Product
                {
                    ProductID = 5,
                    Name = "LL Road Frame - Red, 60",
                    ProductNumber = "FR-R38R-60",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 60,
                    Weight = 1124.9M,
                    ProductCategoryID = 3
                },
                new Product
                {
                    ProductID = 6,
                    Name = "LL Road Frame - Red, 62",
                    ProductNumber = "FR-R38R-62",
                    Color = "Red",
                    StandardCost = 187.1571M,
                    ListPrice = 337.22M,
                    Size = 62,
                    Weight = 1133.98M,
                    ProductCategoryID = 4
                }
            });
            //base.OnModelCreating(modelBuilder);
        }
    }
}
