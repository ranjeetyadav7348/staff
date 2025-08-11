using System;
namespace AuthenticationModule.Models
{
    public interface ILocationThresholdRepository
    {
        /// <summary>
        /// Set method is used to assing a new value to distance threshold for location update
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        LocationThreshold Set(int value);

        /// <summary>
        /// Get method is used to get the assinged distance threshold value
        /// </summary>
        /// <returns></returns>
        LocationThreshold Get();

        /// <summary>
        /// ApplyToUser method is used to assign distance threshold value for location update to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        LocationThreshold ApplyToUser(int userId, int value);
    }
}
