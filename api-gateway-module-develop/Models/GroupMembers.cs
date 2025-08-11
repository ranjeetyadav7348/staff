using System;
namespace APIGatewayModule.Models
{
    public class GroupMembers
    {
        public int Id { get; set; }
        public User Member { get; set; }
        public int GroupId { get; set; }
        public int Status { get; set; }
        public DateTime AddedOn { get; set; }
        public GroupMembers()
        {
        }
    }
}
