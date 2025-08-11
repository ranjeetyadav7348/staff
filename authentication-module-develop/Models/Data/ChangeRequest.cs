using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class ChangeRequest
    {
        [Required(ErrorMessage = "The email address is required")]
        [RegularExpression("^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$", ErrorMessage = "Please enter valid email")]
        [StringLength(40, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 6)]
        public string Email { get; set; }
        [Required(ErrorMessage = "The contact is required")]
        [RegularExpression("^[+]{1}[0-9]{1,3}[0-9]{3,3}[0-9]{7}$", ErrorMessage = "Please provide a valid contact number e.g. +(CountryCode)(CarrierCode/AreaCode)(7 Digits)")]
        public string Contact { get; set; }
        [Required]
        [StringLength(1000)]
        public string Reason { get; set; }
        public ChangeRequest()
        {
        }
    }
}
