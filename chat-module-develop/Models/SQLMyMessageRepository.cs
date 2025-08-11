using System;
using System.Collections.Generic;
using System.Linq;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLMyMessageRepository : IMyMessageRepository
    {
        public AppDbContext context { get; }

        public SQLMyMessageRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to assign a message to a user
        /// </summary>
        /// <param name="myMessage"></param>
        /// <returns></returns>
        public MyMessage Add(MyMessage myMessage)
        {
            context.MyMessages.Add(myMessage);
            context.SaveChanges();
            return myMessage;
        }

        /// <summary>
        /// List message is used to filter assigned messages to a user in a conversation
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<MyMessage> List(int page, int pageSize, int userId, int groupId)
        {
            var messages = context.MyMessages.Where(x => x.UserId == userId && x.GroupId == groupId);
            messages = messages.Skip((page - 1) * pageSize).Take(pageSize);
            return messages;
        }

        /// <summary>
        /// Update method is used to set the status of assigned messages of a user
        /// </summary>
        /// <param name="messageIds"></param>
        /// <param name="userId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<MyMessage> Update(int[] messageIds, int userId, int status)
        {
            var messages = context.MyMessages.Where(x=>  messageIds.Contains(x.MessageId) && x.UserId == userId);
            if (messages == null) {
                return null;
            }
            if (messages.Count() > 0) {
                foreach (var message in messages) {
                    message.Status = status;
                    context.MyMessages.Attach(message);
                    context.Entry(message).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }
                context.SaveChanges();
                return messages;
            }
            return null;
        }

        /// <summary>
        /// ListByUser method is used to get all assigned messages of a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<MyMessage> ListByUser(int userId, int groupId)
        {
            var messages = context.MyMessages.Where(x => x.UserId == userId && x.GroupId == groupId);
            return messages;
        }

        /// <summary>
        /// ListByMessage method is used to get members by an assigned message
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<MyMessage> ListByMessage(int messageId, int groupId)
        {
            var messages = context.MyMessages.Where(x => x.MessageId == messageId && x.GroupId == groupId && x.Status != (int)AppStatus.HIDDEN);
            return messages;
        }

        /// <summary>
        /// ViewByUser method is to get a specific message with id for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="messageId"></param>
        /// <returns></returns>
        public MyMessage ViewByUser(int userId, int messageId)
        {
            var messages = context.MyMessages.Where(x => x.MessageId == messageId && x.UserId == userId && x.Status != (int)AppStatus.HIDDEN);
            if (messages == null) {
                return null;
            }
            if (messages.Count() <= 0) {
                return null;
            }
            
            return messages.First();
        }
    }
}
