using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace ChatModule.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int SenderId { get; set; }
        [DefaultValue("")]
        public string Text { get; set; }
        [DefaultValue(false)]
        public bool IsReply { get; set; }
        [DefaultValue(false)]
        public bool IsEdited { get; set; }
        [DefaultValue(false)]
        public bool IsForwarded { get; set; }
        [DefaultValue(false)]
        public bool HasAttachment { get; set; }
        [DefaultValue("")]
        public string Attachments { get; set; }
        public string FileName { get; set; }
        public double Duration { get; set; }
        [DefaultValue(false)]
        public bool HasLocation { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime SentAt { get; set; }
        public int DeliveryStatus { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
        [NotMapped]
        public int LocalId { get; set; }
        public Chat()
        {
        }
    }
}
