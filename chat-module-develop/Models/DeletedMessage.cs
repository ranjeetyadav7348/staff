using System;
namespace ChatModule.Models
{
    public class DeletedMessage
    {
		public int Id { get; set; }
		public int UserId { get; set; }
        public int GroupId { get; set; }
        public int MessageId { get; set; }
        public DateTime DeletedOn { get; set; }
        public DeletedMessage()
        {
        }
    }
}
