using System;
namespace APIGatewayModule.Models
{
    public class Attachement
    {
        public int Id { get; set; }
        public string AttachementType { get; set; }
        public string MediaLink { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public string Owner { get; set; }
    }
}