using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class UserForForget
    {
        [Required(ErrorMessage = "The username is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [RegularExpression("^[a-zA-Z0-9]+([._-]?[a-zA-Z0-9]+)$", ErrorMessage = "Username must only contain [.-_] or alphanumeric characters e.g. john.doe or john")]
        public string username { get; set; }
        [Required(ErrorMessage = "The answer to the selected security question is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        public string securityAnswer { get; set; }
        public UserForForget()
        {
        }
    }
}
