using System;
namespace ChatModule.Models.Data
{
    public class MissedCallData
    {
        public int CallId { get; set; }
        public int UserId { get; set; }
        public int CallType { get; set; }
        public int GroupId { get; set; }
        public string User { get; set; }
    }
}
