using System;
namespace KeysModule.Models
{
    public class Key
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string Hash { get; set; }
    }
}
