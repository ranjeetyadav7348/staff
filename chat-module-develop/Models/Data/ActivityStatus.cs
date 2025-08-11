using System;
namespace ChatModule.Models.Data
{
    public class ActivityStatus
    {
        public int UserId { get; set; }
        public DateTime LastSeen { get; set; }
        public int Status { get; set; }
    }
}
