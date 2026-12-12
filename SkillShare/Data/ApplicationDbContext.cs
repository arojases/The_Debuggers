using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillShare.Models;

namespace SkillShare.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<LearningRequest> LearningRequests => Set<LearningRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology" },
                new Category { Id = 2, Name = "Music" },
                new Category { Id = 3, Name = "Languages" },
                new Category { Id = 4, Name = "Cooking" },
                new Category { Id = 5, Name = "Art & Design" },
                new Category { Id = 6, Name = "Other" });

            modelBuilder.Entity<Skill>(entity =>
            {
                entity.ToTable("Skills", "public");
                entity.HasKey(skill => skill.Id);

                entity.Property(skill => skill.Title)
                    .IsRequired();

                entity.Property(skill => skill.Description)
                    .IsRequired();

                entity.Property(skill => skill.CreatedAt)
                    .IsRequired();
            });

            modelBuilder.Entity<LearningRequest>(entity =>
            {
                entity.ToTable("LearningRequests", "public");

                entity.HasKey(request => request.Id);

                entity.Property(request => request.LearnerId)
                    .IsRequired();

                entity.Property(request => request.Status)
                    .HasDefaultValue("Pending");

                entity.Property(request => request.CreatedAt)
                    .HasDefaultValueSql("now()");

                entity.HasOne(request => request.Skill)
                    .WithMany()
                    .HasForeignKey(request => request.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}