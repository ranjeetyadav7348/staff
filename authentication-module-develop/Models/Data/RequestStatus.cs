using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class RequestStatus
    {
        [Required]
        public int RequestId { get; set; }
        [Required]
        public int Status { get; set; }
        public RequestStatus()
        {
        }
    }
}
