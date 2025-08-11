using System;
using System.ComponentModel.DataAnnotations;

namespace CallsModule.Models.Data
{
    public class CreateCall
    {
        [Required(ErrorMessage = "CallType value is required")]
        [RegularExpression("[1,2]{1}$", ErrorMessage = "Please provide 1 for Audio, 2 for Video]")]
        public int CallType { get; set; }
        [Required(ErrorMessage = "The contact is required")]
        public string Attendees { get; set; }
        public int GroupId { get; set; }
    }
}
