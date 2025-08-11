using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class CommentValidator
    {
        [Required(ErrorMessage = "Sender name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Task ID is required")]
        public int TaskId { get; set; }
        [Required(ErrorMessage = "Comment text is required")]
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 1)]
        public string Text { get; set; }
    }
}
