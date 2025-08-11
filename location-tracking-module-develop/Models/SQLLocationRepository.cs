using System;
using System.Collections.Generic;
using System.Linq;

namespace LocationTrackingModule.Models
{
    public class SQLLocationRepository : ILocationRepository
    {
        public AppDbContext context { get; }
        public SQLLocationRepository(AppDbContext context)
        {
            this.context = context;
        }

        public Location Create(Location locationData)
        {
            locationData.CreatedOn = DateTime.Now;
            context.Locations.Add(locationData);
            context.SaveChanges();
            return locationData;
        }

        public IEnumerable<Location> Bulk(List<Location> locationsData)
        {
            foreach (var location in locationsData) {
                location.CreatedOn = DateTime.Now;
            }
            context.Locations.AddRange(locationsData);
            context.SaveChanges();
            return locationsData;
        }

        public Location Delete(int id)
        {
            Location location = context.Locations.Find(id);
            if (location == null) {
                return null;
            }
            context.Locations.Remove(location);
            context.SaveChanges();
            return location;
        }

        public IEnumerable<Location> DeleteRange(DateTime startTime, DateTime endTime)
        {
            var locations = context.Locations.Where(location=>location.CreatedOn >= startTime && location.CreatedOn <= endTime);
            context.Locations.RemoveRange(locations);
            context.SaveChanges();
            return locations;
        }

        public IEnumerable<Location> DeleteRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            var locations = context.Locations.Where(location => location.UserId == id && location.CreatedOn >= startTime && location.CreatedOn <= endTime);
            context.Locations.RemoveRange(locations);
            context.SaveChanges();
            return locations;
        }

        public IEnumerable<Location> GetRange(DateTime startTime, DateTime endTime)
        {
            return context.Locations.Where(location => location.CreatedOn >= startTime && location.CreatedOn <= endTime);
        }

        public IEnumerable<Location> GetByUser(int id)
        {
            return context.Locations.Where(location => location.UserId == id);
        }

        public IEnumerable<Location> GetRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            return context.Locations.Where(location => location.UserId == id && location.CreatedOn >= startTime && location.CreatedOn <= endTime);
        }

        public Location Location(int id)
        {
            return context.Locations.Find(id);
        }

        public IEnumerable<Location> Locations()
        {
            return context.Locations;
        }
    }
}
