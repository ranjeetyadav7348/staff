using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class TaskStatus
    {
        [Required(ErrorMessage = "Task ID is required")]
        public int TaskId { get; set; }
        [Required(ErrorMessage = "Progress status is required")]
        public int ProgressStatus { get; set; }
        public string Remarks { get; set; }

        public TaskStatus()
        {
        }
    }
}
