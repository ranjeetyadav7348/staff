using System;
using System.ComponentModel;

namespace ChatModule.Models
{
    public class Group
    {
        public int Id { get; set; }
        [DefaultValue("")]
        public string Title { get; set; }
        [DefaultValue("")]
        public string Description { get; set; }
        [DefaultValue("")]
        public string GroupPicture { get; set; }
        public int CreatedBy { get; set; }
        public int Type { get; set; }
        public int Seen { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Group()
        {
        }
    }
}
