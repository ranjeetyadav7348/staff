using System;
namespace ChatModule.Models.Data
{
    public class ToggleAV
    {
        public int CallId { get; set; }
        public int UserId { get; set; }
        public int Toggle { get; set; }
        public int Type { get; set; }
    }
}
