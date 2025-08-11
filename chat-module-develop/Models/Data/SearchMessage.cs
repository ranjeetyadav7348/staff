using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class SearchMessage
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int GroupId { get; set; }
        public string searchQuery { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
