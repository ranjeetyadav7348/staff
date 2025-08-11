using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int TaskId { get; set; }
        public DateTime AssignedAt { get; set; }
        public Assignment()
        {
        }
    }
}
