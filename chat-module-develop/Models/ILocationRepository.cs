using System;
using System.Collections.Generic;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public interface ILocationRepository
    {
        /// <summary>
        /// View method is used to get a location record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Location View(int id);

        /// <summary>
        /// Locations method is used to get all locations record
        /// </summary>
        /// <returns></returns>
        IEnumerable<Location> Locations();

        /// <summary>
        /// List method is used to filter location records based on given parameters
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Location> List(DateTime startTime, DateTime endTime, int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Add method is used to submit a location record
        /// </summary>
        /// <param name="locationData"></param>
        /// <returns></returns>
        Location Add(Location locationData);

        /// <summary>
        /// Bulk method is used to add multiple location records
        /// </summary>
        /// <param name="locationsData"></param>
        /// <returns></returns>
        IEnumerable<Location> Bulk(List<Location> locationsData);

        /// <summary>
        /// Delete method is used to remove a location record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Location Delete(int id);

        /// <summary>
        /// Delete range method is used to delete mutiple records between given time interval
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        IEnumerable<Location> DeleteRange(DateTime startTime, DateTime endTime);

        /// <summary>
        /// DeleteRangeByUser method is used delete location records of a user by a given interval
        /// </summary>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        IEnumerable<Location> DeleteRangeByUser(int id, DateTime startTime, DateTime endTime);

        /// <summary>
        /// GetByUser method is used to get location records for user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Location> GetByUser(int id);

        /// <summary>
        /// GetRange method is used to get location records by given time interval
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        IEnumerable<Location> GetRange(DateTime startTime, DateTime endTime);

        /// <summary>
        /// GetRangeByUser method is used to get location records for a user within a time period
        /// </summary>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        IEnumerable<Location> GetRangeByUser(int id, DateTime startTime, DateTime endTime);
    }
}
