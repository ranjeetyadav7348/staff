using System;
using System.Collections.Generic;
using System.Linq;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLLocationRepository : ILocationRepository
    {
        public AppDbContext context { get; }
        public SQLLocationRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a record for location
        /// </summary>
        /// <param name="locationData"></param>
        /// <returns></returns>
        public Location Add(Location locationData)
        {
            locationData.CreatedOn = DateTime.Now;
            context.Locations.Add(locationData);
            context.SaveChanges();
            return locationData;
        }

        /// <summary>
        /// Bulk method is used to add multiple location records
        /// </summary>
        /// <param name="locationsData"></param>
        /// <returns></returns>
        public IEnumerable<Location> Bulk(List<Location> locationsData)
        {
            context.Locations.AddRange(locationsData);
            context.SaveChanges();
            return locationsData;
        }

        /// <summary>
        /// Delete method is used to remove a location record based on its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Location Delete(int id)
        {
            Location location = context.Locations.Find(id);
            if (location == null)
            {
                return null;
            }
            context.Locations.Remove(location);
            context.SaveChanges();
            return location;
        }

        /// <summary>
        /// DeleteRange method is used to delete multiple locations based given time interval
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<Location> DeleteRange(DateTime startTime, DateTime endTime)
        {
            var locations = context.Locations.Where(location => location.CreatedOn >= startTime && location.CreatedOn <= endTime);
            context.Locations.RemoveRange(locations);
            context.SaveChanges();
            return locations;
        }

        /// <summary>
        /// DeleteRangeByUser method is used to delete multiple locations of a user within given interval
        /// </summary>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<Location> DeleteRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            var locations = context.Locations.Where(location => location.UserId == id && location.CreatedOn >= startTime && location.CreatedOn <= endTime);
            context.Locations.RemoveRange(locations);
            context.SaveChanges();
            return locations;
        }

        /// <summary>
        /// GetRange method gets all locations with in a given interval
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<Location> GetRange(DateTime startTime, DateTime endTime)
        {
            return context.Locations.Where(location => location.CreatedOn >= startTime && location.CreatedOn <= endTime);
        }


        /// <summary>
        /// GetByUser gets all locations of a user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IEnumerable<Location> GetByUser(int id)
        {
            return context.Locations.Where(location => location.UserId == id);
        }

        /// <summary>
        /// GetRAngeByUser method is used to get location records of a user within a given interval
        /// </summary>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<Location> GetRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            return context.Locations.Where(location => location.UserId == id && location.CreatedOn >= startTime && location.CreatedOn <= endTime);
        }

        /// <summary>
        /// View method is used to get a location record with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Location View(int id)
        {
            return context.Locations.Find(id);
        }

        /// <summary>
        /// Locations method returns all the loations
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Location> Locations()
        {
            return context.Locations;
        }

        /// <summary>
        /// List method is used to filter location records based on a given parameters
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
        public IEnumerable<Location> List(DateTime startTime, DateTime endTime, int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE)
        {
            var locations =  context.Locations.Where(x => x.Id > 0);
            var totalRecords = locations.Count();
            if (pageSize < 1) {
                pageSize = 20;
            }
            var totalPages = totalRecords / pageSize;
            if (page <= 0)
            {
                page = 1;
            }
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            if(startTime != null){
                locations = locations.Where(x => x.CreatedOn >= startTime);
            }

            if(endTime != null){
                locations = locations.Where(x => x.CreatedOn <= endTime);
            }


            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "Id")
                {
                    locations = locations.Where(x => x.Id == Int32.Parse(searchString));
                }
                else if (searchBy == "UserId")
                {
                    locations = locations.Where(x => x.UserId == Int32.Parse(searchString));
                }
            }

            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        locations = locations.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        locations = locations.OrderByDescending(x => x.UserId);
                        break;
                    case "CreatedOn":
                        locations = locations.OrderByDescending(x => x.CreatedOn);
                        break;
                    default:
                        locations = locations.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        locations = locations.OrderBy(x => x.Id);
                        break;
                    case "UserId":
                        locations = locations.OrderBy(x => x.UserId);
                        break;
                    case "CreatedOn":
                        locations = locations.OrderBy(x => x.CreatedOn);
                        break;
                    default:
                        locations = locations.OrderBy(x => x.Id);
                        break;
                }
            }
            locations = locations.Skip((page - 1) * pageSize).Take(pageSize);
            return locations;
        }

    }
}
