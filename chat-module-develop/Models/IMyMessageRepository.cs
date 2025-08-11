using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public interface IMyMessageRepository
    {
        /// <summary>
        /// Add method is used to assing a message to a user
        /// </summary>
        /// <param name="myMessage"></param>
        /// <returns></returns>
        MyMessage Add(MyMessage myMessage);

        /// <summary>
        /// ListByUser method is used to get assigned messages of a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<MyMessage> ListByUser(int userId, int groupId);

        /// <summary>
        /// ListByMessage method is used to get users to whom a message is assigned in a conversation
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<MyMessage> ListByMessage(int messageId, int groupId);

        /// <summary>
        /// ViewByUser method is used to check if a message is assigned to a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="messageId"></param>
        /// <returns></returns>
        MyMessage ViewByUser(int userId, int messageId);

        /// <summary>
        /// Update method is used to change the status of multiple assigned messages for a user
        /// </summary>
        /// <param name="messageIds"></param>
        /// <param name="userId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<MyMessage> Update(int[] messageIds, int userId, int status);

        /// <summary>
        /// List method is used to pagniate assigned messages of a user by a conversation
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<MyMessage> List(int page, int pageSize, int userId, int groupId);
    }
}