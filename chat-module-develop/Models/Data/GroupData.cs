using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public class GroupData: Group
    {
        public Chat lastMessage { get; set; }
        public List<Member> Members { get; set; }
    }
}
