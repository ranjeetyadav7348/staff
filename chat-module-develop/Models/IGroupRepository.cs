using System;
using System.Collections.Generic;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public interface IGroupRepository
    {
        /// <summary>
        /// View method is used to get a conversation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Group View(int id);

        /// <summary>
        /// List method is used to filter conversations based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Group> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Add method is used to create a new conversation
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        Group Add(Group groupData);

        /// <summary>
        /// Update method is used to edit a conversation
        /// </summary>
        /// <param name="groupChanges"></param>
        /// <returns></returns>
        Group Update(Group groupChanges);

        /// <summary>
        /// Delete method is used to remove a conversation record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Group Delete(int id);

        /// <summary>
        /// Delete method is used to remove a conversation record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Group PermanentDelete(int id);

        /// <summary>
        /// Exists method is used to check if a conversation exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Exists(int id);

        int GroupsCountWithStatus(int status, int type);
    }
}
