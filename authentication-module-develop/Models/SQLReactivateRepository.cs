using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLReactivateRepository : IReactivateRepository
    {
        public AppDbContext context { get; }
        public SQLReactivateRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// This method is a filter for reactivation requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Reactivate> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE)
        {
            var reactivateRequests = context.Reactivates.Where(x => x.Id > 0);
            // Checking for default value of page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking for default value of page size
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Filtering records based on given status
            if (status > 0)
            {
                reactivateRequests = reactivateRequests.Where(x => x.Status == status);
            }

            // Checking if a search string is given
            if (!string.IsNullOrEmpty(searchString))
            {
                // Checking search criteria
                if (searchBy == "UserId")
                {
                    reactivateRequests = reactivateRequests.Where(x => x.UserId == Int32.Parse(searchString));
                }
            }

            // Applying sort order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        reactivateRequests = reactivateRequests.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        reactivateRequests = reactivateRequests.OrderByDescending(x => x.UserId);
                        break;
                    case "CreatedAt":
                        reactivateRequests = reactivateRequests.OrderByDescending(x => x.CreatedAt);
                        break;
                    case "Status":
                        reactivateRequests = reactivateRequests.OrderByDescending(x => x.Status);
                        break;
                    default:
                        reactivateRequests = reactivateRequests.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        reactivateRequests = reactivateRequests.OrderBy(x => x.Id);
                        break;
                    case "CreatedAt":
                        reactivateRequests = reactivateRequests.OrderBy(x => x.CreatedAt);
                        break;
                    case "Status":
                        reactivateRequests = reactivateRequests.OrderBy(x => x.Status);
                        break;
                    default:
                        reactivateRequests = reactivateRequests.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            reactivateRequests = reactivateRequests.Skip((page - 1) * pageSize).Take(pageSize);
            return reactivateRequests;
        }

        /// <summary>
        /// This method adds a new reactivation request to the system
        /// </summary>
        /// <param name="reactivate"></param>
        /// <returns></returns>
        public Reactivate Add(Reactivate reactivate)
        {
            context.Reactivates.Add(reactivate);
            context.SaveChanges();
            return reactivate;
        }

        /// <summary>
        /// This method accepts the reactivation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User Accept(int id)
        {
            var reactivate = context.Reactivates.Find(id);
            if (reactivate == null)
            {
                return null;
            }

            // Getting the user object of the account
            User user = context.Users.Find(reactivate.UserId);

            // Checking if the user exists
            if (user == null)
            {
                return null;
            }

            // Setting the status of user to deactivated
            user.Status = (int)AppStatus.ACTIVE;

            // Marking modification flags 
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Status).IsModified = true;

            // Setting account deletion request status
            reactivate.Status = (int)AppStatus.ACTIVE;

            // Marking modification flags
            context.Reactivates.Attach(reactivate);
            context.Entry(reactivate).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Filtering sensitive information
            user.SecurityAnswer = "";
            user.SecurityQuestion = "";
            user.PasswordHash = new byte[] { 0x20 };
            user.PasswordSalt = new byte[] { 0x20 };

            // Returning the deactivated user
            return user;
        }

        /// <summary>
        /// This method rejects the reactivation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User Reject(int id)
        {
            var reactivate = context.Reactivates.Find(id);
            if (reactivate == null)
            {
                return null;
            }


            // Getting the user object of the account
            User user = context.Users.Find(reactivate.UserId);

            // Checking if the user exists
            if (user == null)
            {
                return null;
            }

            // Setting account reactivation request status
            reactivate.Status = (int)AppStatus.REJECTED;

            // Marking modification flags
            context.Reactivates.Attach(reactivate);
            context.Entry(reactivate).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Filtering sensitive information
            user.SecurityAnswer = "";
            user.SecurityQuestion = "";
            user.PasswordHash = new byte[] { 0x20 };
            user.PasswordSalt = new byte[] { 0x20 };

            // Returning the user
            return user;
        }


        /// <summary>
        /// This method deletes an existing record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Reactivate Delete(int id)
        {
            var reactivate = context.Reactivates.Find(id);
            if (reactivate == null)
            {
                return null;
            }
            context.Reactivates.Remove(reactivate);
            context.SaveChanges();
            return reactivate;
        }

        /// <summary>
        /// This method is to view a specific record with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Reactivate View(int id)
        {
            var reactivate = context.Reactivates.Find(id);
            return reactivate;
        }


        /// <summary>
        /// this method is used to view active record with user Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Reactivate ViewByUserId(int userId)
        {
            // Getting account reactivation request of a given user
            var reactivates = context.Reactivates.Where(x => x.UserId == userId && x.Status == (int)AppStatus.PENDING);

            // Checking if there exist a record
            if (reactivates == null)
            {
                return null;
            }
            if (reactivates.Count() > 0)
            {
                // Returning the most recent record
                return reactivates.Last();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// ReactivateRequestsCountWithStatus method does the accounting for reactivate requests based on status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int ReactivateRequestsCountWithStatus(int status)
        {
            // Getting filtered account reactivate requests
            var reactivateRequests = context.Reactivates.Where(x => x.Status == status);

            // Returning count of filtered requests
            return reactivateRequests.Count();
        }
    }
}
