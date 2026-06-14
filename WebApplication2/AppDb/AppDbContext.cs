using Microsoft.EntityFrameworkCore;
using SchoolSystem.Models;

namespace SchoolSystem.AppDb
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<Student> students { get; set; }
        public DbSet<Teacher> teachers { get; set; }    
        public DbSet<Subject> subjects { get; set; }
        public DbSet<Laptop> laptops { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasMany(x => x.Teacher).WithMany(x => x.students);
            modelBuilder.Entity<Student>().HasOne(x => x.laptop).WithOne(x => x.Student).HasForeignKey<Laptop>(x=> x.StudentId);
            modelBuilder.Entity<Teacher>().HasOne(x => x.Subject).WithMany(x => x.Teachers);
        }


    }
}
