using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models
{
    public class Connection
    {
        public int Id { get; set; }
        public string ConnectionString { get; set; }
        public int UserId { get; set; }
        public bool Connected { get; set; }
        public Connection()
        {
        }
    }
}
