using System;
using System.Collections.Generic;
using DispatchDeliveryModule.Helpers;

namespace DispatchDeliveryModule.Models
{
    public interface IAssignmentRepository
    {

        /// <summary>
        /// Add method is used to assign a task to a user
        /// </summary>
        /// <param name="assignment"></param>
        /// <returns></returns>
        Assignment Add(Assignment assignment);

        /// <summary>
        /// List method is used to filter records based on parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Assignment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// View method is used to get a record based on its id
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns></returns>
        Assignment View(int assignmentId);

        /// <summary>
        /// Delete method is used to remove a record with give id
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns></returns>
        Assignment Delete(int assignmentId);

        /// <summary>
        /// Delete by task method is used to remove all assigned records to a task
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        IEnumerable<Assignment> DeleteByTask(int taskId);

        /// <summary>
        /// Exists method is used to check if a task is assigned to a user
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Assignment Exists(int taskId, int userId);
    }
}
