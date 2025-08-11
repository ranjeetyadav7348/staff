using System;
using Microsoft.EntityFrameworkCore;

namespace KeysModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Key> Keys { get; set; }
    }
}
