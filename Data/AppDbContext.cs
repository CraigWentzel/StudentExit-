using Microsoft.EntityFrameworkCore;
using StudentExit.Models;

namespace StudentExit.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Authorization> Authorizations { get; set; }
        public DbSet<Scan> Scans { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Aysla Roypen", QRCode = "AYSLA001" },
                new Student { Id = 2, Name = "Craig Wentzel", QRCode = "CRAIG001" },
                new Student { Id = 3, Name = "Elijah Davids", QRCode = "ELIJAH001" },
                new Student { Id = 4, Name = "Lee Anne Williams", QRCode = "LEE001" },
                new Student { Id = 5, Name = "Luna Williams", QRCode = "LUNA001" },
                new Student { Id = 6, Name = "Nahum Davids", QRCode = "NAHUM001" },
                new Student { Id = 7, Name = "Robyn Davids", QRCode = "ROBYN001" },
                new Student { Id = 8, Name = "Zachary Roypen", QRCode = "ZACH001" }
            );
            modelBuilder.Entity<Student>()
             .HasIndex(s => s.QRCode)
             .IsUnique();
        }
    }
}
