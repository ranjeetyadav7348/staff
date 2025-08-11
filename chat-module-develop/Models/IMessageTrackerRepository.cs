using System;
namespace ChatModule.Models
{
    public interface IMessageTrackerRepository
    {
        /// <summary>
        /// Add method is used to add record for messages a user has received
        /// </summary>
        /// <param name="messageTracker"></param>
        /// <returns></returns>
        MessageTracker Add(MessageTracker messageTracker);

        /// <summary>
        /// View method is used to get which messages a users has received
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        MessageTracker View(int UserId);
    }
}
