using System;
namespace ChatModule.Models.Data
{
    public class UpdateGroupData
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string GroupPicture { get; set; }
        public UpdateGroupData()
        {
        }
    }
}
