using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class UserStatus
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int AccountStatus { get; set; }
        [StringLength(200, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        public string Remarks { get; set; }
        public UserStatus()
        {
        }
    }
}
