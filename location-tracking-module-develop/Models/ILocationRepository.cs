using System;
using System.Collections.Generic;

namespace LocationTrackingModule.Models
{
    public interface ILocationRepository
    {
        Location Location(int id);
        IEnumerable<Location> Locations();
        Location Create(Location locationData);
        IEnumerable<Location> Bulk(List<Location> locationsData);
        Location Delete(int id);
        IEnumerable<Location> DeleteRange(DateTime startTime, DateTime endTime);
        IEnumerable<Location> DeleteRangeByUser(int id, DateTime startTime, DateTime endTime);
        IEnumerable<Location> GetByUser(int id);
        IEnumerable<Location> GetRange(DateTime startTime, DateTime endTime);
        IEnumerable<Location> GetRangeByUser(int id, DateTime startTime, DateTime endTime);
    }
}
