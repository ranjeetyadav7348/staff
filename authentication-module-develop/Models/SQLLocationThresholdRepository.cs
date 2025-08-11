using System;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLLocationThresholdRepository : ILocationThresholdRepository
    {
        public AppDbContext context { get; }
        public SQLLocationThresholdRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Set method is used to assing a new value to distance threshold for location update
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public LocationThreshold ApplyToUser(int userId, int value)
        {
            // Getting targeted user
            var user = context.Users.Find(userId);

            // Setting threshold value
            user.LocationThreshold = value;

            // Attaching updated user object
            context.Users.Attach(user);

            // marking change flag for updated property
            context.Entry(user).Property(x => x.LocationThreshold).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning the threshold object
            return new LocationThreshold() { Value = value };
        }

        /// <summary>
        /// Get method is used to get the assinged distance threshold value
        /// </summary>
        /// <returns></returns>
        public LocationThreshold Get()
        {
            // Getting default threshold object
            var locationThreshold = new LocationThreshold() { Value = 50 };

            // Getting updated threshold
            var locationThresholds = context.LocationThresholds.Where(x => x.Id > 0);

            // if no thresholds are available return the default value
            if (locationThresholds == null)
            {
                return locationThreshold;
            }

            if (locationThresholds.Count() <= 0)
            {
                return locationThreshold;
            }

            // If threshold object exits return the first in line
            return locationThresholds.First();
        }

        /// <summary>
        /// ApplyToUser method is used to assign distance threshold value for location update to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public LocationThreshold Set(int value)
        {
            // Preparing location threshold object
            var locationThreshold = new LocationThreshold() { Value = value };

            // Checking if a threshold record exists already
            var noValueFlag = false;
            var locationThresholds = context.LocationThresholds.Where(x => x.Id>0);
            if (locationThresholds == null) {
                noValueFlag = true;
            }

            if (locationThresholds.Count() <= 0) {
                noValueFlag = true;
            }

            // Adding threshold value to database in case of record does not exist
            if (noValueFlag)
            {
                context.LocationThresholds.Add(locationThreshold);
            }
            else
            {
                // If record exists updating the record 
                locationThreshold = locationThresholds.First();

                // Setting value
                locationThreshold.Value = value;

                // Attaching updated value
                context.LocationThresholds.Attach(locationThreshold);

                // Marking updated field
                context.Entry(locationThreshold).Property(x => x.Value).IsModified = true;
            }

            //Saving database  state
            context.SaveChanges();

            // Returning updated record
            return locationThreshold;
        }
    }
}
