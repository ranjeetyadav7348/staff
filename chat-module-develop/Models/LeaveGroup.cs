using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models
{
    public class LeaveGroup
    {
		public int Id { get; set; }
        public int UserId { get; set; }
        [Required]
        public int GroupId { get; set; }
        [Required]
        public string Reason { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public LeaveGroup()
        {
        }
    }
}
