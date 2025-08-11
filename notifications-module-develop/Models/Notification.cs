using System;
namespace NotificationsModule.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public int Entity { get; set; }
        public int EntityId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public Notification()
        {
        }
    }
}
