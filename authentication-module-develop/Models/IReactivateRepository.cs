using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IReactivateRepository
    {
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
        IEnumerable<Reactivate> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// This method adds a new reactivation request to the system
        /// </summary>
        /// <param name="reactivate"></param>
        /// <returns></returns>
        Reactivate Add(Reactivate reactivate);

        /// <summary>
        /// This method accepts the reactivation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        User Accept(int id);

        /// <summary>
        /// This method rejects the reactivation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        User Reject(int id);


        /// <summary>
        /// This method deletes an existing record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Reactivate Delete(int id);

        /// <summary>
        /// This method is to view a specific record with Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Reactivate View(int id);

        /// <summary>
        /// this method is used to view active record with user Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Reactivate ViewByUserId(int userId);

        /// <summary>
        /// ReactivateRequestsCountWithStatus method does the accounting for reactivate requests based on status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int ReactivateRequestsCountWithStatus(int status);
    }
}
