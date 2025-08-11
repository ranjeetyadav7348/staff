using System;
namespace DispatchDeliveryModule.Models
{
    public class Notification
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Entity { get; set; }
        public string Target { get; set; }
        public Object Data { get; set; }
        public Notification()
        {
        }
    }
}
 