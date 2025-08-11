using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLIPHistoryRepository : IIPHistoryRepository
    {
        public AppDbContext context { get; }
        public SQLIPHistoryRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to submit a record to the database
        /// </summary>
        /// <param name="iPHistory"></param>
        /// <returns></returns>
        public IPHistory Add(IPHistory iPHistory)
        {
            // Adding a record to database
            context.IPHistories.Add(iPHistory);

            // Saving database state
            context.SaveChanges();

            // Returning newly created record
            return iPHistory;
        }

        /// <summary>
        /// Delete method is used to remove a record from database
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public IPHistory Delete(int Id)
        {
            // Getting a record based on its ID
            var iPHistory = context.IPHistories.Find(Id);

            // Checking if the record exists
            if (iPHistory == null) {
                return null;
            }

            // Removing record from database
            context.IPHistories.Remove(iPHistory);

            // Saving database state
            context.SaveChanges();

            // Returning the record
            return iPHistory;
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
        public IEnumerable<IPHistory> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 1)
        {

            // Getting all records
            var iPHistories = context.IPHistories.Where(x => x.Id > 0);

            // Checking default value of page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking default value of page size
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Fltering records based on given status
            if (status > 0)
            {
                iPHistories = iPHistories.Where(x => x.Status == status);
            }
            else
            {
                iPHistories = iPHistories.Where(x => x.Status > -1);
            }

            // Checking if a search query is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                // Applying search query based on search criterion
                if (searchBy == "UserId")
                {
                    iPHistories = iPHistories.Where(x => x.UserId == Int32.Parse(searchString));
                }
            }

            // Applying sort order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        iPHistories = iPHistories.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedAt":
                        iPHistories = iPHistories.OrderByDescending(x => x.CreatedAt);
                        break;
                    case "Status":
                        iPHistories = iPHistories.OrderByDescending(x => x.Status);
                        break;
                    case "UserId":
                        iPHistories = iPHistories.OrderByDescending(x => x.UserId);
                        break;
                    default:
                        iPHistories = iPHistories.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        iPHistories = iPHistories.OrderBy(x => x.Id);
                        break;
                    case "CreatedAt":
                        iPHistories = iPHistories.OrderBy(x => x.CreatedAt);
                        break;
                    case "Status":
                        iPHistories = iPHistories.OrderBy(x => x.Status);
                        break;
                    case "UserId":
                        iPHistories = iPHistories.OrderBy(x => x.UserId);
                        break;
                    default:
                        iPHistories = iPHistories.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            iPHistories = iPHistories.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning filtered records
            return iPHistories;
        }


        /// <summary>
        /// View method is used to get a specific records based on its ID
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public IPHistory View(int Id)
        {
            // Getting a record based on its ID
            var iPHistory = context.IPHistories.Find(Id);

            // Checking if the record exists
            if (iPHistory == null)
            {
                return null;
            }

            // Returning the record
            return iPHistory;
        }


        /// <summary>
        /// ViewByUser method is used to get records of a given user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public IEnumerable<IPHistory> ViewByUser(int UserId)
        {
            // Getting records of a give user by user ID
            var iPHistory = context.IPHistories.Where(x => x.UserId == UserId);

            // Checking if records exist
            if (iPHistory == null)
            {
                return null;
            }

            // Returning the records
            return iPHistory;
        }

        /// <summary>
        /// RecentByUser method is used to get most recent record by a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public IPHistory RecentByUser(int UserId)
        {
            // Getting all records of a user by user ID
            var iPHistory = context.IPHistories.Where(x => x.UserId == UserId);

            // Checking if records exist
            if (iPHistory == null)
            {
                return null;
            }
            if (iPHistory.Count() <= 0)
            {
                return null;
            }

            // Returning the most recent record
            return iPHistory.Last();
        }
    }
}
