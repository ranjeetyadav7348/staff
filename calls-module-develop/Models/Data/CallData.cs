using System;
namespace CallsModule.Models.Data
{
    public class CallData
    {
        public int Id { get; set; }
        public int DialedBy { get; set; }
        public DateTime DialedAt { get; set; }
        public int CallType { get; set; }
        public bool IsGroupCall { get; set; }
        public int GroupId { get; set; }
        public int Status { get; set; }
        public int AddedNow { get; set; }
        public Attendee[] Attendees { get; set; }
    }
}
