using System;
using System.Collections.Generic;
using DispatchDeliveryModule.Helpers;

namespace DispatchDeliveryModule.Models
{
    public interface ITaskRepository
    {
        /// <summary>
        /// Add method is used to create a new task record
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task Add(Task task);

        /// <summary>
        /// Update method is used to edit an existing record
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        Task Update(Task updatedTask);

        /// <summary>
        /// Update progress method is used to update the task progress 
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        Task UpdateProgress(Task updatedTask);

        /// <summary>
        /// View method is used to get a record with its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task View(int id);

        /// <summary>
        /// List method is used to filter a record based on given ID
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Task> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// ListAllByUser method is used to get all tasks of a user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task[] ListAllByUser(int id);

        /// <summary>
        /// ListAllByStatu method is used to list all tasks with a given status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        Task[] ListAllByStatus(int status);

        /// <summary>
        /// ListAllByProgress method is used to get all tasks with a given progress status
        /// </summary>
        /// <param name="progressStatus"></param>
        /// <returns></returns>
        Task[] ListAllByProgress(int progressStatus);

        // Delete method is used to delete a task based on its ID
        Task Delete(int id);

        int TasksCountWithStatusAndPriority(int typeStatus = -1, int priority = -1);
    }
}
