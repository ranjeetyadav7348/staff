using System;
using System.Collections.Generic;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public interface IDeletedMessageRepository
    {
        /// <summary>
        /// Add method is used to add a delted message record to the database
        /// </summary>
        /// <param name="deletedMessage"></param>
        /// <returns></returns>
        DeletedMessage Add(DeletedMessage deletedMessage);

        /// <summary>
        /// View method is used to fetch a deleted message record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DeletedMessage View(int id);

        /// <summary>
        /// List method is used to filter deleted messages based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<DeletedMessage> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        ///  Restore method is used to reset the messages status to active
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DeletedMessage Restore(int id);

        /// <summary>
        /// ListByGroup method is used to get deleted messages of a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<DeletedMessage> ListByGroup(int groupId);

        /// <summary>
        /// ListByUser method is used to get deleted messages of a users
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<DeletedMessage> ListByUser(int userId);

        /// <summary>
        /// ListByUserInGroup method is used to list messages of a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<DeletedMessage> ListByUserInGroup(int userId, int groupId);
    }
}
