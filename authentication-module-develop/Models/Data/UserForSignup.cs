using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class UserForSignup
    {
        [Required(ErrorMessage = "The name is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name must contain alphabets and spaces only")]
        public string name { get; set; }
        [Required(ErrorMessage = "The email address is required")]
        [RegularExpression("^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$", ErrorMessage = "Please enter valid email")]
        [StringLength(40, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 6)]
        public string email { get; set; }
        [Required(ErrorMessage = "The username is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [RegularExpression("^[a-zA-Z0-9]+([._-]?[a-zA-Z0-9]+)$", ErrorMessage = "Username must only contain [.-_] or alphanumeric characters e.g. john.doe or john")]
        public string username { get; set; }
        [Required(ErrorMessage = "The contact is required")]
        [RegularExpression("^[+]{1}[0-9]{1,3}[0-9]{3,3}[0-9]{7}$", ErrorMessage = "Please provide a valid contact number e.g. +(CountryCode)(CarrierCode/AreaCode)(7 Digits)")]
        public string contact { get; set; }
        [Required(ErrorMessage = "The gender is required")]
        [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Please enter valid value. e.g Male, Female, or Other")]
        public string gender { get; set; }

        [Required(ErrorMessage = "Terms must be accepted to use this application")]
        [RegularExpression("^accepted$", ErrorMessage = "The value should be 'accepted'")]
        public string terms { get; set; }
        [Required(ErrorMessage = "The password is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 5)]
        public string password { get; set; }
        [StringLength(100, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [Required(ErrorMessage = "The security question is required")]
        [RegularExpression("^[a-zA-Z0-9']+(([?.]?[ ]?[a-zA-Z0-9'])*|([ ]?[-_+/*]?[ ]?[a-zA-Z0-9']))*[?]{1}$", ErrorMessage = "Question must be a gramatically and syntatically accurate statement")]
        public string securityQuestion { get; set; }
        [Required(ErrorMessage = "The answer to the selected security question is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        public string securityAnswer { get; set; }
    }
}
