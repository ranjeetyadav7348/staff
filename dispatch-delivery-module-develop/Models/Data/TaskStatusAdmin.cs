using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class TaskStatusAdmin
    {
        [Required]
        public int TaskId { get; set; }
        [Required]
        public int Status { get; set; }
        public string Reason { get; set; }
        public TaskStatusAdmin()
        {
        }
    }
}
