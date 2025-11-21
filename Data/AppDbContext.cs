using Microsoft.EntityFrameworkCore;
using CMCS.Models;

namespace CMCS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimItem> ClaimItems { get; set; }
        public DbSet<SupportingDocument> SupportingDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Role).IsRequired().HasMaxLength(50);
            });

            // Configure Claim entity and relationships
            modelBuilder.Entity<Claim>(entity =>
            {
                entity.HasKey(c => c.ClaimId);
                entity.Property(c => c.ClaimId).ValueGeneratedOnAdd();

                // Relationship: Claim has one Lecturer (User)
                entity.HasOne(c => c.Lecturer)
                      .WithMany(u => u.SubmittedClaims)
                      .HasForeignKey(c => c.LecturerUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship: Claim has one Coordinator (User) - optional
                entity.HasOne(c => c.ProcessedByCoordinator)
                      .WithMany(u => u.ProcessedByCoordinatorClaims)
                      .HasForeignKey(c => c.ProcessedByCoordinatorId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);

                // Relationship: Claim has one Manager (User) - optional
                entity.HasOne(c => c.ProcessedByManager)
                      .WithMany(u => u.ProcessedByManagerClaims)
                      .HasForeignKey(c => c.ProcessedByManagerId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);

                entity.Property(c => c.Month).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Year).IsRequired();
                entity.Property(c => c.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(c => c.Status).IsRequired().HasMaxLength(50);
                entity.Property(c => c.RejectionReason).HasMaxLength(500);
                entity.Property(c => c.DateSubmitted).IsRequired();
                entity.Property(c => c.DateProcessed).IsRequired(false);
            });

            // Configure ClaimItem entity
            modelBuilder.Entity<ClaimItem>(entity =>
            {
                entity.HasKey(ci => ci.ClaimItemId);
                entity.Property(ci => ci.ClaimItemId).ValueGeneratedOnAdd();

                // Relationship: ClaimItem belongs to one Claim
                entity.HasOne(ci => ci.Claim)
                      .WithMany(c => c.ClaimItems)
                      .HasForeignKey(ci => ci.ClaimId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(ci => ci.ModuleCode).IsRequired().HasMaxLength(20);
                entity.Property(ci => ci.Description).IsRequired().HasMaxLength(255);
                entity.Property(ci => ci.DateOfWork).IsRequired();
                entity.Property(ci => ci.HoursWorked).HasColumnType("decimal(10,2)");
                entity.Property(ci => ci.HourlyRate).HasColumnType("decimal(10,2)");
            });

            // Configure SupportingDocument entity
            modelBuilder.Entity<SupportingDocument>(entity =>
            {
                entity.HasKey(sd => sd.DocumentId);
                entity.Property(sd => sd.DocumentId).ValueGeneratedOnAdd();

                // Relationship: SupportingDocument belongs to one Claim
                entity.HasOne(sd => sd.Claim)
                      .WithMany(c => c.SupportingDocuments)
                      .HasForeignKey(sd => sd.ClaimId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(sd => sd.OriginalFileName).IsRequired().HasMaxLength(255);
                entity.Property(sd => sd.StoredFileName).IsRequired().HasMaxLength(255);
                entity.Property(sd => sd.FileType).IsRequired().HasMaxLength(100);
                entity.Property(sd => sd.UploadDate).IsRequired();
            });

            // Seed initial data
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FirstName = "Sarah", LastName = "Smith", Email = "sarah.smith@university.ac.za", Role = "Lecturer" },
                new User { UserId = 2, FirstName = "Alex", LastName = "Johnson", Email = "alex.johnson@university.ac.za", Role = "Coordinator" },
                new User { UserId = 3, FirstName = "David", LastName = "Brown", Email = "david.brown@university.ac.za", Role = "Manager" },
                new User { UserId = 4, FirstName = "Admin", LastName = "User", Email = "admin@university.ac.za", Role = "Admin" }
            );
        }
    }
}
