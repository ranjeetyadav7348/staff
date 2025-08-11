using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public interface IChatRepository
    {
        /// <summary>
        /// Chat method is used to get a message with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Chat View(int id);

        /// <summary>
        /// Chats method is used to get all the messages
        /// </summary>
        /// <returns></returns>
        IEnumerable<Chat> List();

        /// <summary>
        /// Create method is used to add a new message to database
        /// </summary>
        /// <param name="chatData"></param>
        /// <returns></returns>
        Chat Add(Chat chatData);

        /// <summary>
        /// Update method is used to edit a message
        /// </summary>
        /// <param name="chatChanges"></param>
        /// <returns></returns>
        Chat Update(Chat chatChanges);

        /// <summary>
        /// Delete method is used to permanently delete a message
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Chat Delete(int id, int userId);

        /// <summary>
        /// SoftDelete method is used to set the status of message to deleted
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Chat SoftDelete(int id, int userId);

        /// <summary>
        /// LatesByGroup method returns the last message sent in the conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Chat LatestByGroup(int groupId);

        /// <summary>
        /// LatestByUserInGroup method returns the last message for a particular user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Chat LatestByUserInGroup(int userId, int groupId);

        /// <summary>
        /// GetByUser method gets the message of a users
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Chat> GetByUser(int id);

        /// <summary>
        /// GetByGroup method gets the message of a conversation later than the lastMessageId parameters
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="lastMessageId"></param>
        /// <returns></returns>
        IEnumerable<Chat> GetByGroup(int groupId, int lastMessageId = 0);

        /// <summary>
        /// GetByUserInGroup method returns the message for a user in a conversation starting from the given message ID
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="startFromId"></param>
        /// <returns></returns>
        IEnumerable<Chat> GetByUserInGroup(int userId, int groupId, int startFromId = 0);

        /// <summary>
        /// GetMessages method is used to get messages for a user in from a conversation with pagination
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        Object GetMessages(int userId, int groupId, int page = 1, int pageSize=40, string order = "DESC");

        /// <summary>
        /// ChatExists method is used to check if a message exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool ChatExists(int id);

        /// <summary>
        /// GetUserMedia method is used to get files shared by user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Object GetUserMedia(int userId, int groupId, int page = 1, int pageSize = 40);

        /// <summary>
        /// SearchMessages method is used to search based on given text
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        Object SearchMessages(int userId, int groupId, string searchQuery="", int page = 1, int pageSize = 40);


        int MessageCountWihtStatus(int status, int senderId, int type);
    }
}
