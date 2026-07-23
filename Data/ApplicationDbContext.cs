using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<User> Users { get; set; }

        public DbSet<Seller> Sellers { get; set; }

        public DbSet<Skill> Skills { get; set; }

        public DbSet<SellerSkill> SellerSkills { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Brand> Brands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // User  - Seller (One to One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Seller)
                .WithOne(s => s.User)
                .HasForeignKey<Seller>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seller - Product (One to Many)
            modelBuilder.Entity<Seller>()
                .HasMany(s => s.Products)
                .WithOne(p => p.Seller)
                .HasForeignKey(p => p.SellerId);

            // Product - Brand (One to Many)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Brands)
                .WithOne(b => b.Product)
                .HasForeignKey(b => b.ProductId);

            // SellerSkill (Many to Many)
            modelBuilder.Entity<SellerSkill>()
                .HasKey(ss => new { ss.SellerId, ss.SkillId });

            modelBuilder.Entity<SellerSkill>()
                .HasOne(ss => ss.Seller)
                .WithMany(s => s.SellerSkills)
                .HasForeignKey(ss => ss.SellerId);

            modelBuilder.Entity<SellerSkill>()
                .HasOne(ss => ss.Skill)
                .WithMany(s => s.SellerSkills)
                .HasForeignKey(ss => ss.SkillId);

            // Decimal Precision
            modelBuilder.Entity<Brand>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);
        }
    }
}