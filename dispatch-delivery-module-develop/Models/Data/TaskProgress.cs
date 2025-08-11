using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class TaskProgress
    {
        [Required(ErrorMessage = "Task ID is required")]
        public int TaskId { get; set; }
        [Required(ErrorMessage = "Progress value is required")]
        public int Progress { get; set; }

        public TaskProgress()
        {
        }
    }
}