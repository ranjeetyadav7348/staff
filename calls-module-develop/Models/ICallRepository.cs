using System;
using System.Collections.Generic;
using CallsModule.Helpers;

namespace CallsModule.Models
{
    public interface ICallRepository
    {
        /// <summary>
        /// Add method is used to create a new call record whenever a call is made by someone
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        Call Add(Call call);

        /// <summary>
        /// View method is used to get a specific record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Call View(int id);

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
        IEnumerable<Call> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Update method is used to edit existing record
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        Call Update(Call call);

        /// <summary>
        /// Delete method is used to remove an existing record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Call Delete(int id);

        /// <summary>
        /// Delete method is used to remove existing record from database before a given call id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Call> DeleteBefore(int id);


        int CallCounter(int Type, int isGroup);
    }
}
