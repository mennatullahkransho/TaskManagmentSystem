using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagmentSystem.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<TaskItem> TaskItems => Set<TaskItem>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=TaskManager_Db;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // علاقة User مع المهام: حذف اليوزر يحذف مهامه تلقائيًا
            modelBuilder.Entity<User>()
                .HasMany(u => u.TaskItems)
                .WithOne(t => t.User!)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // علاقة Category مع المهام: حذف الـ Category يجعل CategoryId فارغ بدل ما يمسح المهام
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Category)
                .WithMany(c => c.TaskItems)
                .HasForeignKey(t => t.CategoryId)
                .IsRequired(false) // لازم يكون nullable
                .OnDelete(DeleteBehavior.SetNull);


            // حد أقصى لطول الـ Priority
            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Priority)
                .HasMaxLength(16);
        }
    }
}
