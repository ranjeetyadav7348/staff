using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// Question model defines the database table that keeps the records of security questions
    /// </summary>
    public class Question
    {
        public int Id { get; set; }
        [StringLength(100, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 2)]
        [Required(ErrorMessage = "The security question is required")]
        [RegularExpression("^[a-zA-Z0-9']+(([?.]?[ ]?[a-zA-Z0-9'])*|([ ]?[-_+/*]?[ ]?[a-zA-Z0-9']))*[?]{1}$", ErrorMessage = "Question must be a gramatically and syntatically accurate statement.")]
        public string Statement { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
    }
}
