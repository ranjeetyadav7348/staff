using System;
using System.Linq;

namespace ChatModule.Models
{
    public class SQLMessageTrackerRepository : IMessageTrackerRepository
    {
        AppDbContext context { get; set; }
        public SQLMessageTrackerRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used create or update a message tracker record for a user (Messages that are received by a user)
        /// </summary>
        /// <param name="messageTracker"></param>
        /// <returns></returns>
        public MessageTracker Add(MessageTracker messageTracker)
        {
            var messageTrackers = context.MessageTrackers.Where(x => x.UserId == messageTracker.UserId);
            if (messageTrackers.Count() > 0)
            {
                var temp = messageTrackers.First();
                temp.ChatId = messageTracker.ChatId;
                context.MessageTrackers.Attach(temp);
                context.Entry(temp).Property(x => x.ChatId).IsModified = true;
                context.SaveChanges();
                return temp;
            }
            context.MessageTrackers.Add(messageTracker);
            context.SaveChanges();
            return messageTracker;
        }

        /// <summary>
        /// View method is used to get the message tracker record of a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public MessageTracker View(int UserId)
        {
            var messageTrackers = context.MessageTrackers.Where(x => x.UserId == UserId);
            if (messageTrackers.Count() > 0)
            {
                var temp = messageTrackers.First();
                return temp;
            }
            return null;
        }
    }
}
