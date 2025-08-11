using System;
namespace APIGatewayModule.Models
{
    public class LocationHistory
    {
        public int Id { get; set; }
        public User User { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime CreatedOn { get; set; }
        public LocationHistory()
        {
        }
    }
}
