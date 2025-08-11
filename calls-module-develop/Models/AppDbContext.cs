using System;
using Microsoft.EntityFrameworkCore;

namespace CallsModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Call> Calls { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
    }
}
