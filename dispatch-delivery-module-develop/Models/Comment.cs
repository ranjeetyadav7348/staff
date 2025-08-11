using System;
namespace DispatchDeliveryModule.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string Text { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public Comment()
        {
        }
    }
}
