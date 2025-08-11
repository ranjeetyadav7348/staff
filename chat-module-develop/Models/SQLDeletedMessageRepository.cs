using System;
using System.Collections.Generic;
using System.Linq;

namespace ChatModule.Models
{
    public class SQLDeletedMessageRepository : IDeletedMessageRepository
    {
        public AppDbContext context { get; }
        public SQLDeletedMessageRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to mark a method as deleted message for a user
        /// </summary>
        /// <param name="deletedMessage"></param>
        /// <returns></returns>
        public DeletedMessage Add(DeletedMessage deletedMessage)
        {
            var deletedMessages = context.DeletedMessages.Where( x => x.MessageId == deletedMessage.Id);
            if (deletedMessages != null)
            {
                if (deletedMessages.Count() > 0)
                {
                    return null;
                }
            }
            else {
                return null;
            }
            context.DeletedMessages.Add(deletedMessage);
            context.SaveChanges();
            return deletedMessage;
        }

        /// <summary>
        /// List method is used to filter deleted message based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<DeletedMessage> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// ListByGroup method is used to list deleted message for a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<DeletedMessage> ListByGroup(int groupId)
        {
            var deletedMessages = context.DeletedMessages.Where(x => x.GroupId == groupId);
            return deletedMessages;
        }

        /// <summary>
        /// ListByUser method is used to list deleted messages for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<DeletedMessage> ListByUser(int userId)
        {
            var deletedMessages = context.DeletedMessages.Where(x => x.UserId == userId);
            return deletedMessages;
        }

        /// <summary>
        /// Restore method is used to unmark a deleted message
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeletedMessage Restore(int id)
        {
            var deletedMessage = context.DeletedMessages.Find(id);
            if (deletedMessage == null) {
                return null;
            }
            context.DeletedMessages.Remove(deletedMessage);
            context.SaveChanges();
            return deletedMessage;
        }

        /// <summary>
        /// View method is used to get a deleted message record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeletedMessage View(int id)
        {
            return context.DeletedMessages.Find(id);
        }

        /// <summary>
        /// ListByUserInGroup method is used to get deleted message of a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<DeletedMessage> ListByUserInGroup(int userId, int groupId)
        {
            var deletedMessages = context.DeletedMessages.Where(x => x.UserId == userId && x.GroupId == groupId);
            return deletedMessages;
        }
    }
}
