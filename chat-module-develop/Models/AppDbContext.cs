using System;
using Microsoft.EntityFrameworkCore;

namespace ChatModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<MyMessage> MyMessages { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Connection> Connections { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<MessageTracker> MessageTrackers { get; set; }
        public DbSet<SeenMessage> SeenMessages { get; set; }
        public DbSet<LeaveGroup> LeaveGroupRequests { get; set; }
        public DbSet<DeletedMessage> DeletedMessages { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }
        public DbSet<Activity> Activities { get; set; }
        
    }
}
