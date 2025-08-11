using System;
using System.Collections.Generic;
using System.Linq;

namespace DispatchDeliveryModule.Models
{
    public class SQLCommentRepository : ICommentRepository
    {
        public AppDbContext context { get; }
        public SQLCommentRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to submit a new record to database
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public Comment Add(Comment comment)
        {
            // Updating the object
            comment.CreatedOn = DateTime.Now;

            // Adding comment to database
            context.Comments.Add(comment);

            // Saving databse state
            context.SaveChanges();

            // Returning the record
            return comment;
        }

        /// <summary>
        /// Delete method is used to remove a record from database
        /// </summary>
        /// <param name="commentId"></param>
        /// <returns></returns>
        public Comment Delete(int commentId)
        {
            // Getting the record based on its id
            var comment = context.Comments.Find(commentId);

            // Checking if the record exists
            if (comment == null)
            {
                return null;
            }

            // Removing record from database
            context.Comments.Remove(comment);

            // Saving database status
            context.SaveChanges();

            // Returning the record
            return comment;
        }

        /// <summary>
        /// List method is used to filter the record based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Comment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            // Getting all comments from database
            var comments = context.Comments.Where(x => x.Id > 0);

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

            // Checking if a searchQuery exists
            if (!string.IsNullOrEmpty(searchString))
            {
                // Filtering records based on search criterion
                if (searchBy == "Id")
                {
                    comments = comments.Where(x => x.Id == Int32.Parse(searchString));
                }
                else if (searchBy == "UserId")
                {
                    comments = comments.Where(x => x.UserId == Int32.Parse(searchString));
                }
                else if (searchBy == "TaskId")
                {
                    comments = comments.Where(x => x.TaskId == Int32.Parse(searchString));
                }

            }

            // Setting sort order based on given paramters
            if (sortOrder == "DESC")
            {
                // Applying sorting absed on given sort criterion
                switch (orderBy)
                {
                    case "Id":
                        comments = comments.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        comments = comments.OrderByDescending(x => x.UserId);
                        break;
                    case "TaskId":
                        comments = comments.OrderByDescending(x => x.TaskId);
                        break;
                    default:
                        comments = comments.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        comments = comments.OrderBy(x => x.Id);
                        break;
                    case "UserId":
                        comments = comments.OrderBy(x => x.UserId);
                        break;
                    case "TaskId":
                        comments = comments.OrderBy(x => x.TaskId);
                        break;
                    default:
                        comments = comments.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination to filtered records
            comments = comments.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning records
            return comments;
        }


        /// <summary>
        /// View method is used to get a record based on its ID
        /// </summary>
        /// <param name="commentId"></param>
        /// <returns></returns>
        public Comment View(int commentId)
        {
            // Getting and returning a comment
            return context.Comments.Find(commentId);
        }

        /// <summary>
        /// DeleteByTask method is used to delete comments based on task ID
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public IEnumerable<Comment> DeleteByTask(int taskId)
        {
            // Getting comments based on task ID
            var comments = context.Comments.Where(x => x.TaskId == taskId);
            if (comments.Count() <= 0)
            {
                return null;
            }

            // Removing comments from database
            context.Comments.RemoveRange(comments.ToArray());

            // Saving database state
            context.SaveChanges();

            // Returning the removed records
            return comments;
        }

        /// <summary>
        /// ListAllByTask method is used to get all comments of a task
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public Comment[] ListAllByTask(int taskId)
        {
            // Getting all comments
            var comments = context.Comments.Where(x => x.TaskId == taskId);
            if (comments.Count() <= 0)
            {
                return null;
            }

            // Returning records
            return comments.ToArray();
        }

        
    }
}
