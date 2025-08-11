using System;
using System.Collections.Generic;
using DispatchDeliveryModule.Helpers;

namespace DispatchDeliveryModule.Models
{
    public interface ICommentRepository
    {
        /// <summary>
        /// Add method is used to submit a task comment to database
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        Comment Add(Comment comment);

        /// <summary>
        /// View method is used to get a record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Comment View(int id);

        /// <summary>
        /// List method is used to filter records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Comment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// ListAllByTask method is used to get all records of a task
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        Comment[] ListAllByTask(int taskId);

        /// <summary>
        /// Delete method is used to delete a comment
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Comment Delete(int id);

        /// <summary>
        /// Delete by task method is used to delete all comments of a task by its id
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        IEnumerable<Comment> DeleteByTask(int taskId);
    }
}
