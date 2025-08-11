using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IChangeRepository
    {
        /// <summary>
        /// List method is used to filter account change requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Change> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING);

        /// <summary>
        /// Add method is used to submit an account details change request
        /// </summary>
        /// <param name="change"></param>
        /// <returns></returns>
        Change Add(Change change);

        /// <summary>
        /// AcceptChanges method is used to accept the pending changes of a specific request
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        User AcceptChanges(int changeId);

        /// <summary>
        /// RejectChanges method is used to reject the pending changes of a specific request
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        Change RejectChanges(int changeId);

        /// <summary>
        /// Delete method is used to delete a specific account changes request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Change Delete(int id);

        /// <summary>
        /// View method is used to view a specific account change request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Change View(int id);

        /// <summary>
        /// ViewByUserId method is used to view account detils change request by user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Change ViewByUserId(int userId);

        /// <summary>
        /// StatusBasedRequest method is used to do accounting of existing requests based on their status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int StatusBasedRequests(int status);
    }
}
