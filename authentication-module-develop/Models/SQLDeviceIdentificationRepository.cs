using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLDeviceIdentificationRepository : IDeviceIdentificationRepository
    {
        public AppDbContext context { get; }
        public SQLDeviceIdentificationRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to submit a device identification record to the system
        /// </summary>
        /// <param name="deviceIdentification"></param>
        /// <returns></returns>
        public DeviceIdentification Add(DeviceIdentification deviceIdentification)
        {
            // Adding a device identification record to databas
            context.DeviceIdentifications.Add(deviceIdentification);

            // Saving database state
            context.SaveChanges();

            // Returning the record
            return deviceIdentification;
        }


        /// <summary>
        /// Delete method is used to remove a device identification record from database
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public DeviceIdentification Delete(int Id)
        {
            // Getting a specific record based on its id
            var deviceIdentification = context.DeviceIdentifications.Find(Id);

            // Checking if record exists in database
            if (deviceIdentification == null)
            {
                return null;
            }

            // Removing the given record from database
            context.DeviceIdentifications.Remove(deviceIdentification);

            // Saving database state
            context.SaveChanges();

            // Returning deleted record
            return deviceIdentification;
        }


        /// <summary>
        /// List method is used to filter device identification records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<DeviceIdentification> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 1)
        {
            // Getting all device identificaitn records
            var deviceIdentifications = context.DeviceIdentifications.Where(x => x.Id > 0);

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

            // Getting records based on a given status
            if (status > 0)
            {
                deviceIdentifications = deviceIdentifications.Where(x => x.Status == status);
            }
            else
            {
                deviceIdentifications = deviceIdentifications.Where(x => x.Status > -1);
            }

            // Checking if a search query is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                // Applying serach query based on search criterion
                if (searchBy == "UserId")
                {
                    deviceIdentifications = deviceIdentifications.Where(x => x.UserId == Int32.Parse(searchString));
                }
            }

            // Applying sorting order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        deviceIdentifications = deviceIdentifications.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedAt":
                        deviceIdentifications = deviceIdentifications.OrderByDescending(x => x.CreatedAt);
                        break;
                    case "Status":
                        deviceIdentifications = deviceIdentifications.OrderByDescending(x => x.Status);
                        break;
                    case "UserId":
                        deviceIdentifications = deviceIdentifications.OrderByDescending(x => x.UserId);
                        break;
                    default:
                        deviceIdentifications = deviceIdentifications.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        deviceIdentifications = deviceIdentifications.OrderBy(x => x.Id);
                        break;
                    case "CreatedAt":
                        deviceIdentifications = deviceIdentifications.OrderBy(x => x.CreatedAt);
                        break;
                    case "Status":
                        deviceIdentifications = deviceIdentifications.OrderBy(x => x.Status);
                        break;
                    case "UserId":
                        deviceIdentifications = deviceIdentifications.OrderBy(x => x.UserId);
                        break;
                    default:
                        deviceIdentifications = deviceIdentifications.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination to the records
            deviceIdentifications = deviceIdentifications.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning the filtered records
            return deviceIdentifications;
        }


        /// <summary>
        /// View method is used to get a specific records based on record ID
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public DeviceIdentification View(int Id)
        {
            // Getting a specific device identification record based on its ID
            var deviceIdentification = context.DeviceIdentifications.Find(Id);

            // Checking if the record exists
            if (deviceIdentification == null)
            {
                return null;
            }

            // Returning the record
            return deviceIdentification;
        }

        /// <summary>
        /// ViewByUser method is used to get device identification records of a specific user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public IEnumerable<DeviceIdentification> ViewByUser(int UserId)
        {
            // Getting device identification records based on user ID
            var deviceIdentifications = context.DeviceIdentifications.Where(x => x.UserId == UserId);

            // Checking if records exist
            if (deviceIdentifications == null)
            {
                return null;
            }

            // Returning the records
            return deviceIdentifications;
        }

        /// <summary>
        /// RecentByUser method is used to get the most recent record added by a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public DeviceIdentification RecentByUser(int UserId)
        {
            // Getting all records of a given user
            var deviceIdentification = context.DeviceIdentifications.Where(x => x.UserId == UserId);

            // Checking if the records exist
            if (deviceIdentification == null)
            {
                return null;
            }
            if (deviceIdentification.Count() <= 0)
            {
                return null;
            }

            // Returning the most recent record
            return deviceIdentification.Last();
        }
    }
}
