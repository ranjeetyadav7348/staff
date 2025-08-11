using System;
using Microsoft.EntityFrameworkCore;

namespace FilesAndMediaModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Attachment> Attachments { get; set; }

    }
}
