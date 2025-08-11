using System;
using System.Collections.Generic;
using System.Linq;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLSeenMessageRepository :  ISeenMessgeRepository
    {
        AppDbContext context { get; set; }
        public SQLSeenMessageRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a record or update the existing record for seen messages marker
        /// </summary>
        /// <param name="seenMessage"></param>
        /// <returns></returns>
        public SeenMessage Add(SeenMessage seenMessage)
        {
            var messages = context.SeenMessages.Where(x => x.GroupId == seenMessage.GroupId && x.UserId == seenMessage.UserId);
            if (messages == null) {
                seenMessage.SeenAt = DateTime.Now;
                context.SeenMessages.Add(seenMessage);
                context.SaveChanges();
                return seenMessage;
            }

            if (messages.Count() <= 0) {
                seenMessage.SeenAt = DateTime.Now;
                context.SeenMessages.Add(seenMessage);
                context.SaveChanges();
                return seenMessage;
            }

            var message = messages.First();
            message.SeenAt = DateTime.Now;
            message.MessageId = seenMessage.MessageId;
            context.SeenMessages.Attach(message);
            context.Entry(message).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return message;
        }

        /// <summary>
        /// ReadMessage method is used to get the seen message marker for a group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public int ReadMessage(int groupId)
        {
            var messages = context.SeenMessages.Where(x => x.GroupId == groupId);
            if (messages == null) {
                return 0;
            }
            if (messages.Count() <= 0) {
                return 0;
            }
            var members = context.Members.Where(x => x.GroupId == groupId && x.Status == (int)AppStatus.ACTIVE);
            if (members.Count() == messages.Count())
            {
                var lowest = 0;
                foreach (var message in messages) {
                    if (lowest <= 0) {
                        lowest = message.MessageId;
                    }

                    if (lowest > message.MessageId) {
                        lowest = message.MessageId;
                    }
                }
                return lowest;
            }
            else {
                return 0;
            }

        }

        /// <summary>
        /// List method is used to get seen messages markers of all conversations
        /// </summary>
        /// <returns></returns>
        public IEnumerable<SeenMessage> List()
        {
            return context.SeenMessages;
        }

        /// <summary>
        /// ListByGroup method is used to get seen message markers of all users
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<SeenMessage> ListByGroup(int groupId)
        {
            return context.SeenMessages.Where(x => x.GroupId == groupId);
        }
    }
}
