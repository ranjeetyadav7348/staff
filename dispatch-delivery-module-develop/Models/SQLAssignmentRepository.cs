using System;
using System.Collections.Generic;
using System.Linq;

namespace DispatchDeliveryModule.Models
{
    public class SQLAssignmentRepository : IAssignmentRepository
    {
        public AppDbContext context { get; }
        public SQLAssignmentRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to submit a record to database
        /// </summary>
        /// <param name="assignment"></param>
        /// <returns></returns>
        public Assignment Add(Assignment assignment)
        {
            // Assingin time to assingment object
            assignment.AssignedAt = DateTime.Now;

            // Adding object to database
            context.Assignments.Add(assignment);

            // Saving database state
            context.SaveChanges();

            // Returning record
            return assignment;
        }

        /// <summary>
        /// Delete method is used to remove a record from database
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns></returns>
        public Assignment Delete(int assignmentId)
        {
            // Getting a record from database
            var assignment = context.Assignments.Find(assignmentId);

            // Checking if record was found
            if (assignment == null) {
                return null;
            }

            // Removing record from database
            context.Assignments.Remove(assignment);

            // Saving database state
            context.SaveChanges();

            // Returning record
            return assignment;
        }

        /// <summary>
        /// List method is used to filter records based on given paramters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Assignment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            // Getting all assignment records
            var assignments = context.Assignments.Where(x => x.Id > 0);

            // Checking default value of page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking default value of pageSize
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Checking if the search query exists
            if (!string.IsNullOrEmpty(searchString))
            {
                // Filtering records based on given search criterion
                if (searchBy == "Id")
                {
                    assignments = assignments.Where(x => x.Id == Int32.Parse(searchString));
                }
                else if (searchBy == "UserId")
                {
                    assignments = assignments.Where(x => x.UserId == Int32.Parse(searchString));
                }
                else if (searchBy == "TaskId")
                {
                    assignments = assignments.Where(x => x.TaskId == Int32.Parse(searchString));
                }

            }


            // Sorting records based on given sort order
            if (sortOrder == "DESC")
            {
                // Sorting records based on sort criterion
                switch (orderBy)
                {
                    case "Id":
                        assignments = assignments.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        assignments = assignments.OrderByDescending(x => x.UserId);
                        break;
                    case "TaskId":
                        assignments = assignments.OrderByDescending(x => x.TaskId);
                        break;
                    default:
                        assignments = assignments.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        assignments = assignments.OrderBy(x => x.Id);
                        break;
                    case "UserId":
                        assignments = assignments.OrderBy(x => x.UserId);
                        break;
                    case "TaskId":
                        assignments = assignments.OrderBy(x => x.TaskId);
                        break;
                    default:
                        assignments = assignments.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination to filtered records
            assignments = assignments.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning filtered records
            return assignments;
        }

        /// <summary>
        /// View method is used to get a record based on its ID
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns></returns>
        public Assignment View(int assignmentId)
        {
            // Getting and returning a record from database
            return context.Assignments.Find(assignmentId);
        }

        /// <summary>
        /// DeleteByTask method is used to remove all records based on a given task
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public IEnumerable<Assignment> DeleteByTask(int taskId)
        {
            // Getting all assignments of a task
            var assignments = context.Assignments.Where(x => x.TaskId == taskId);
            if (assignments.Count() <= 0) {
                return null;
            }

            // Removing records from database
            context.Assignments.RemoveRange(assignments.ToArray());

            // Saving database state
            context.SaveChanges();

            // Returning deleted records
            return assignments;
        }

        /// <summary>
        /// Exists method is used to check if a task is assigned to a user 
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Assignment Exists(int taskId, int userId)
        {
            // Getting assignments based on user id and task id
            var assignment = context.Assignments.Where(x => x.TaskId == taskId && x.UserId == userId);
            if (assignment.Count() <= 0)
            {
                return null;
            }

            // Returning the record
            return assignment.First();
        }
    }
}
