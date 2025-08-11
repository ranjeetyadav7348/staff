using System;
using System.Collections.Generic;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public interface IConnectionRepository
    {
        /// <summary>
        /// CreateConnection method adds the connection or updates the connectin string of Chat Hub for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        Connection CreateConnection(int userId, string connectionString);

        /// <summary>
        /// GetConnection method is used to get a connection string with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Connection GetConnection(int id);

        /// <summary>
        /// GetConnectionByUser method is used to get user connection string by user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Connection GetConnectionByUser(int userId);

        /// <summary>
        /// GetConnections method is used to filter connection strings based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Connection> GetConnections(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// DeleteByUser method is used to delete connection string for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Connection DeleteByUser(int userId);

        /// <summary>
        /// Delete method is used to delete a record with connections string
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        Connection Delete(string connectionString);

        /// <summary>
        /// Update method is used to edit a connection record
        /// </summary>
        /// <param name="connectionChanges"></param>
        /// <returns></returns>
        Connection Update(Connection connectionChanges);

        /// <summary>
        /// ConnectionExists checks is a connection records exists for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        bool ConnectionExists(int userId);
    }
}
