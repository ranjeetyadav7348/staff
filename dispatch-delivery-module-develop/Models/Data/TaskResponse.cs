using System;
namespace DispatchDeliveryModule.Models.Data
{
    public class TaskResponse
    {
        public Task Task { get; set; }
        public User[] AssignedTo { get; set; }
        public Assignment[] Assignments { get; set; }
        public TaskResponse()
        {
        }
    }
}
