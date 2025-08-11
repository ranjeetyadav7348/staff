using System;
namespace CallsModule.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CallId { get; set; }
        public int RingDuration { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime EndedAt { get; set; }
        public bool IsSilent { get; set; }
        public bool IsCaller { get; set; }

        // Missed : 1, Received : 2, Cancelled: 3, Busy: 4
        public int CallProgress { get; set; }

        // Audio : 1, Video : 2
        public int CallType { get; set; }
        public int Status { get; set; }
        public Attendee()
        {
        }
    }
}
