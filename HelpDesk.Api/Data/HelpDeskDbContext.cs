using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data
{
    public class HelpDeskDbContext : DbContext
    {
        public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Description).IsRequired().HasMaxLength(2000);
                entity.Property(t => t.Priority).IsRequired().HasMaxLength(50);
                entity.Property(t => t.Status).IsRequired().HasMaxLength(50);
                entity.Property(t => t.RaisedBy).IsRequired().HasMaxLength(100);
                entity.Property(t => t.CreatedDate).IsRequired();
            });

            // Seed sample data for testing and demonstration
            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    Id = 1,
                    Title = "VPN Access Request",
                    Description = "Need remote access VPN credentials for working from home.",
                    Priority = "High",
                    Status = "Open",
                    RaisedBy = "John Doe",
                    CreatedDate = new DateTime(2026, 8, 1, 10, 0, 0, DateTimeKind.Utc)
                },
                new Ticket
                {
                    Id = 2,
                    Title = "Software License Renewal",
                    Description = "Visual Studio Professional license expired today.",
                    Priority = "Medium",
                    Status = "In Progress",
                    RaisedBy = "Alice Smith",
                    CreatedDate = new DateTime(2026, 8, 3, 14, 30, 0, DateTimeKind.Utc)
                },
                new Ticket
                {
                    Id = 3,
                    Title = "Monitor Flicker Issue",
                    Description = "Secondary display flickers intermittently when using HDMI.",
                    Priority = "Low",
                    Status = "Closed",
                    RaisedBy = "Robert Johnson",
                    CreatedDate = new DateTime(2026, 8, 5, 9, 15, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
