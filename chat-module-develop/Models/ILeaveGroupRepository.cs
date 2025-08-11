using System;
using System.Collections.Generic;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public interface ILeaveGroupRepository
    {
        /// <summary>
        /// View method is used to get a leave conversation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        LeaveGroup View(int id);

        /// <summary>
        /// ViewByUser method is used to get leave conversation request of a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<LeaveGroup> ViewByUser(int userId);

        /// <summary>
        /// ViewByGroup method is used to get leave conversation requests for a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<LeaveGroup> ViewByGroup(int groupId);

        /// <summary>
        /// ViewByUserInGroup method is used to get leave conversation request of a user for a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        LeaveGroup ViewByUserInGroup(int userId, int groupId);

        /// <summary>
        /// List method is used to filter leave conversatin requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<LeaveGroup> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Add method is used to create a leave conversation request
        /// </summary>
        /// <param name="leaveGroup"></param>
        /// <returns></returns>
        LeaveGroup Add(LeaveGroup leaveGroup);

        /// <summary>
        /// Update method is used to update the leave conversation request
        /// </summary>
        /// <param name="leaveGroup"></param>
        /// <returns></returns>
        LeaveGroup Update(LeaveGroup leaveGroup);

        /// <summary>
        /// Delete method is used to remove the leave conversation request record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        LeaveGroup Delete(int id);
    }
}
