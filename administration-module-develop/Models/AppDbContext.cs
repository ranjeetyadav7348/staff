using System;
using Microsoft.EntityFrameworkCore;

namespace AdministrationModule.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
