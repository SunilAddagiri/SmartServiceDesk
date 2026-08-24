using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartServiceDesk.Models.Domain;
using SmartServiceDesk.Models.Identity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartServiceDesk.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);  

            //“A Ticket has one User(CreatedBy / UpdatedBy / AssignedTo).
            //That User can have many Tickets.
            //But if the User is deleted, DO NOT delete the Ticket.”
            builder.Entity<Ticket>()
                .HasOne(t=> t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t =>t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>()
                .HasOne(t=> t.UpdatedByUser)
                .WithMany()
                .HasForeignKey(t=>t.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>()
                .HasOne(t=>t.AssignedToUser)
                .WithMany()
                .HasForeignKey(t=> t.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
