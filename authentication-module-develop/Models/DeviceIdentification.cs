using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// DeviceIdentification model defines the database table for keeping the metadata related to IP and device information
    /// </summary>
    public class DeviceIdentification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string IMEI { get; set; }
        public string IMSI { get; set; }
        public string MANUFACTURER { get; set; }
        public string MODEL { get; set; }
        public string NETWORK { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
        public DeviceIdentification()
        {
        }
    }
}
