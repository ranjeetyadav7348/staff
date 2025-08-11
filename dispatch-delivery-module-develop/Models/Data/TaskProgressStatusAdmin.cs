using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class TaskProgressStatusAdmin
    {
        [Required]
        public int TaskId { get; set; }
        [Required]
        public string Reason { get; set; }
    }
}
