using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class UserForDirectChange
    {
        [Required(ErrorMessage = "The name is required")]
        [StringLength(25, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name must contain alphabets and spaces only")]
        public string Name { get; set; }
        public string ImagePath { get; set; }
        [RegularExpression("^((Male){1}|(Female){1})$", ErrorMessage = "Please enter valid value. e.g Male or Female")]
        public string Gender { get; set; }
        public UserForDirectChange()
        {
        }
    }
}
