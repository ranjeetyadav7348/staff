using System;
namespace AuthenticationModule.Models
{
    /// <summary>
    /// LocationThreshold model keeps the value of the distance threshold value for location update
    /// </summary>
    public class LocationThreshold
    {
        public int Id { get; set; }
        public int Value { get; set; }
    }
}
