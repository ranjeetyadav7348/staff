using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IDeviceIdentificationRepository
    {
        /// <summary>
        /// Add method is used to add a device details record to the system
        /// </summary>
        /// <param name="deviceIdentification"></param>
        /// <returns></returns>
		DeviceIdentification Add(DeviceIdentification deviceIdentification);

        /// <summary>
        /// View method is used to view a specific device details record
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        DeviceIdentification View(int Id);

        /// <summary>
        /// ViewByUser is used to view a specific user's device details records
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        IEnumerable<DeviceIdentification> ViewByUser(int UserId);

        /// <summary>
        /// RecentByUser method is used to view the latest device details record for a given user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        DeviceIdentification RecentByUser(int UserId);

        /// <summary>
        /// List method is a filter to view device details records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<DeviceIdentification> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING);

        /// <summary>
        /// Delete method is used to delete a specific device details record
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        DeviceIdentification Delete(int Id);
	}
}
