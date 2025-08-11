using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IIPHistoryRepository
    {
        /// <summary>
        /// This metod adds a new record of IP by a user
        /// </summary>
        /// <param name="iPHistory"></param>
        /// <returns></returns>
        IPHistory Add(IPHistory iPHistory);

        /// <summary>
        /// This method shows a specific record of IP with ID
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        IPHistory View(int Id);


        /// <summary>
        /// This method is used to view IP history of a specific user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        IEnumerable<IPHistory> ViewByUser(int UserId);

        /// <summary>
        /// This method is used to get the most recent IP
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        IPHistory RecentByUser(int UserId);

        /// <summary>
        /// This method is used to filter IP history records
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<IPHistory> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING);

        /// <summary>
        /// Delete a specific record with ID
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        IPHistory Delete(int Id);
    }
}
