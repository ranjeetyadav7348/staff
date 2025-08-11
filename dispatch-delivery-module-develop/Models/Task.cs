using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models
{
    public class Task
    {
        public int Id { get; set; }
        [StringLength(50)]
        public string Title { get; set; }
        [StringLength(1000)]
        public string Description { get; set; }
        [StringLength(1000)]
        public string PickupAddress { get; set; }
        public float PickupLat { get; set; }
        public float PickupLng { get; set; }
        [StringLength(1000)]
        public string DropoffAddress { get; set; }
        public float DropoffLat { get; set; }
        public float DropoffLng { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime BeginsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
        public int Status { get; set; }
        public int ProgressStatus { get; set; }
        public int Progress { get; set; }
        public int Priority { get; set; }
        [StringLength(2000)]
        public string ClosingRemarks { get; set; }
        public int Type { get; set; }
        public Task()
        {
        }
    }
}