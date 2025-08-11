using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class UserForReset
    {
        [Required(ErrorMessage = "The answer to the selected security question is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        public string answer { get; set; }
        [Required(ErrorMessage = "The password is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 5)]
        public string password { get; set; }
        [Required(ErrorMessage = "The password is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 5)]
        public string oldPassword { get; set; }
    }
}