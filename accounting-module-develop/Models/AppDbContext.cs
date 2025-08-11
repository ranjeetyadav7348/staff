using System;
using Microsoft.EntityFrameworkCore;

namespace AccountingModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
