using System;
using System.Collections.Generic;
using System.Linq;

namespace DispatchDeliveryModule.Models
{
    public class SQLTaskRepository : ITaskRepository
    {
        public AppDbContext context { get; }

        public SQLTaskRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a record into database
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public Task Add(Task task)
        {
            // Adding a record to database
            context.Tasks.Add(task);

            // Saving database state
            context.SaveChanges();

            // Returning the record
            return task;
        }

        /// <summary>
        /// Update method is used to edit an existing task
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        public Task Update(Task updatedTask)
        {
            // Attach udated task to database
            context.Tasks.Attach(updatedTask);
            context.Entry(updatedTask).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            // Save database state
            context.SaveChanges();

            // Returning the record
            return updatedTask;
        }

        /// <summary>
        /// UpdateProgress method is used to update prgress percentage of a task
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        public Task UpdateProgress(Task updatedTask)
        {
            // Assigning updated value to the record
            context.Tasks.Attach(updatedTask);
            context.Entry(updatedTask).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            // Saving database state
            context.SaveChanges();

            // Returning the record
            return updatedTask;
        }

        /// <summary>
        /// View method is used to get a record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task View(int id)
        {
            // Getting and returning task method
            return context.Tasks.Find(id);
        }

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
        public IEnumerable<Task> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            // Get all tasks
            var tasks = context.Tasks.Where(x => x.Id > 0);

            // Checking default value for Page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking default value for pageSize
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Checking if a serach query is present
            if (!string.IsNullOrEmpty(searchString))
            {
                // Filtering records based on serach criterion
                if (searchBy == "Id")
                {
                    tasks = tasks.Where(x => x.Id == Int32.Parse(searchString));
                }
                else if (searchBy == "Title")
                {
                    tasks = tasks.Where(x => x.Title.Contains(searchString));
                }
                else if (searchBy == "Description")
                {
                    tasks = tasks.Where(x => x.Description.Contains(searchString));
                }

            }

            // Applying sort order based on given prameter
            if (sortOrder == "DESC")
            {
                // Applying sorting based on sorting criterion 
                switch (orderBy)
                {
                    case "Id":
                        tasks = tasks.OrderByDescending(x => x.Id);
                        break;
                    case "BeginsAt":
                        tasks = tasks.OrderByDescending(x => x.BeginsAt);
                        break;
                    case "EndsAt":
                        tasks = tasks.OrderByDescending(x => x.EndsAt);
                        break;
                    case "StartedAt":
                        tasks = tasks.OrderByDescending(x => x.StartedAt);
                        break;
                    case "FinishedAt":
                        tasks = tasks.OrderByDescending(x => x.FinishedAt);
                        break;
                    case "CreatedAt":
                        tasks = tasks.OrderByDescending(x => x.CreatedAt);
                        break;
                    default:
                        tasks = tasks.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        tasks = tasks.OrderBy(x => x.Id);
                        break;
                    case "BeginsAt":
                        tasks = tasks.OrderBy(x => x.BeginsAt);
                        break;
                    case "EndsAt":
                        tasks = tasks.OrderBy(x => x.EndsAt);
                        break;
                    case "StartedAt":
                        tasks = tasks.OrderBy(x => x.StartedAt);
                        break;
                    case "FinishedAt":
                        tasks = tasks.OrderBy(x => x.FinishedAt);
                        break;
                    case "CreatedAt":
                        tasks = tasks.OrderBy(x => x.CreatedAt);
                        break;
                    default:
                        tasks = tasks.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination to filtered records
            tasks = tasks.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning tasks
            return tasks;
        }

        /// <summary>
        /// Delete method is used to remove an existing task from databse
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task Delete(int id)
        {
            // Getting a task based on its ID
            Task task = context.Tasks.Find(id);
            if (task != null)
            {
                // Removing task from database
                context.Tasks.Remove(task);

                // Saving database state
                context.SaveChanges();
            }

            // Returning the task object
            return task;
        }

        /// <summary>
        /// ListAllByUser method is used to get all records of a user with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task[] ListAllByUser(int id)
        {
            // Getting and returning tasks based on user id
            return context.Tasks.Where(x => x.CreatedBy == id).ToArray();
        }

        /// <summary>
        /// GetAllByStatus method is used to get all tasks with a given status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public Task[] ListAllByStatus(int status)
        {
            // Getting and returning tasks based on a status
            return context.Tasks.Where(x => x.Status == status).ToArray();
        }

        /// <summary>
        /// ListAllByProgress method is used to get tasks based on given progress status
        /// </summary>
        /// <param name="progressStatus"></param>
        /// <returns></returns>
        public Task[] ListAllByProgress(int progressStatus)
        {
            // Getting and returning tasks based on a given progress status
            return context.Tasks.Where(x => x.ProgressStatus == progressStatus).ToArray();
        }

        public int TasksCountWithStatusAndPriority(int progressStatus = -1, int priority = -1)
        {
            var tasks = context.Tasks.Where(x => x.Id > 0);
            if (progressStatus > 0)
            {
                tasks = tasks.Where(x => x.ProgressStatus == progressStatus);
            }

            if (priority > 0)
            {
                tasks = tasks.Where(x => x.Priority == priority);
            }

            return tasks.Count();
        }
    }
}
