using Microsoft.EntityFrameworkCore;
using server.Entities;

namespace server.Data
{
    public class DataContex:DbContext
    {
        private readonly IConfiguration _config;
        public DataContex(DbContextOptions<DataContex> options, IConfiguration config) : base(options)
        {
            _config = config;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conn = _config["ConnectionStrings:Auth"] ?? throw new Exception("Connection String Missing");
            string dbName = _config["ConnectionStrings:DbName"]?? throw new Exception("Database Name Missing");
            string dbUser = _config["ConnectionStrings:DbUserId"]?? throw new Exception("Database User Missing");
            string dbPassword = _config["ConnectionStrings:DbPassword"]?? throw new Exception("Database Password Missing");
            string connectionString = string.Format(conn, dbUser, dbPassword, dbName);
            optionsBuilder.UseSqlServer(connectionString);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Thumbnail)
                .WithOne(i => i.Product)
                .HasForeignKey<Product>(p => p.ThumbnailId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Category>()
                .HasOne(p=>p.Image)
                .WithOne(i=>i.Category)
                .HasForeignKey<Category>(c=>c.ImageId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Brand>()
                .HasOne(p => p.Image)
                .WithOne(i => i.Brand)
                .HasForeignKey<Brand>(b => b.ImageId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.OriginalPrice)
                .HasPrecision(18, 2);

                entity.Property(p => p.DiscountPercentage)
                .HasColumnType("decimal(5, 2)")
                .IsRequired(false);

                entity.Property(p => p.DiscountAmount)
                .HasColumnType("decimal(18, 2)")
                .IsRequired(false);
            });
                
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<User> users { get; set; }
        public DbSet<Brand> brands { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<ProductReview> productsReviews { get; set; }
        public DbSet<Image> images { get; set; }
        public DbSet<WishList> WishLists { get; set; }
        public DbSet<WishListItem> WishListItems { get; set; }
    }
}
