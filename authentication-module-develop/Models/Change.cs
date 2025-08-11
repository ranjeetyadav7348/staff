using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// Change model defines the database table that keeps records of requests to alter sensitive account details
    /// </summary>
    public class Change
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required(ErrorMessage = "The email address is required")]
        [RegularExpression("^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$", ErrorMessage = "Please enter valid email")]
        [StringLength(40, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 6)]
        public string Email { get; set; }
        //[Required]
        //[StringLength(50)]
        //public string Email { get; set; }
        //[Required]
        //[StringLength(20)]
        //public string Contact { get; set; }
        [Required(ErrorMessage = "The contact is required")]
        [RegularExpression("^[+]{1}[0-9]{1,3}[0-9]{3,3}[0-9]{7}$", ErrorMessage = "Please provide a valid contact number e.g. +(CountryCode)(CarrierCode/AreaCode)(7 Digits)")]
        public string Contact { get; set; }
        [Required]
        [StringLength(1000)]
        public string Reason { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public Change()
        {
        }

        
    }
}
