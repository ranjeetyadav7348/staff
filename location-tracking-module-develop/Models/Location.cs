using System;
using System.ComponentModel.DataAnnotations;

namespace LocationTrackingModule.Models
{
    public class Location
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public float Latitude { get; set; }
        [Required]
        public float Longitude { get; set; }
        public DateTime CreatedOn { get; set; }
        public Location()
        {
        }
    }
}
