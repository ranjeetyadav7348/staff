using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class TaskValidator
    {

        [Required(ErrorMessage = "Title of the task is required")]
        [StringLength(50, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 1)]
        public string Title { get; set; }
        [Required(ErrorMessage = "Description of the task is required")]
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 1)]
        public string Description { get; set; }
        [Required(ErrorMessage = "Pickup address of the task is required")]
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 1)]
        public string PickupAddress { get; set; }
        public float PickupLat { get; set; }
        public float PickupLng { get; set; }
        [Required(ErrorMessage = "Dropoff address of the task is required")]
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 1)]
        public string DropoffAddress { get; set; }
        public float DropoffLat { get; set; }
        public float DropoffLng { get; set; }
        public int CreatedBy { get; set; }
        [Required(ErrorMessage = "When this task is supposed to be started?")]
        public DateTime BeginsAt { get; set; }
        [Required(ErrorMessage = "When this task is supposed to be ended?")]
        public DateTime EndsAt { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
        public int Priority { get; set; }
    }
}
