using System;
namespace AuthenticationModule.Models.Data
{
    public class AddDevice
    {
        public string IMEI { get; set; }
        public string IMSI { get; set; }
        public string MANUFACTURER { get; set; }
        public string MODEL { get; set; }
        public string NETWORK { get; set; }
        public AddDevice()
        {
        }
    }
}
