using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class MessageFilter
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int GroupId { get; set; }
        [Required]
        public int Page { get; set; }
        [Required]
        public int PageSize { get; set; }
        public string order { get; set; }
        public MessageFilter()
        {
        }
    }
}
