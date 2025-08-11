using System;
namespace ChatModule.Models
{
    public class ResponseData
    {
		public int Action { get; set; }
        public int CallId { get; set; }
        public int AttendantId { get; set; }
        public ResponseData()
        {
        }
    }
}
