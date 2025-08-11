using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IUserRepository
    {
        /// <summary>
        /// This method adds a new user to database. This is backbone method of Register API
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <returns>
        /// This method returns null or User object on successfull execution.
        /// </returns>
        User Add(User user, string password);

        /// <summary>
        /// This method is the backbone for authenticate or login API
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>
        /// This method returns null or User object on successfull execution. 
        /// </returns>
        User Authenticate(string username, string password);

        /// <summary>
        /// This method is used to get users with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        User GetUser(int id);

        /// <summary>
        /// This method is used to get security question of the user
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        string SecurityQuestion(string username);

        /// <summary>
        /// To get more than one users at a time with given IDs.
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        IEnumerable<User> GetUsersByRange(int[] ids);

        /// <summary>
        /// This is the filter to get users according to given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<User> GetUsers(int page = 1, int pageSize = 20, string searchString = "", string searchBy="", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// This function is used to delete user with a given ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        User Delete(int id);

        /// <summary>
        /// This method is used to update complete user details. only for admin.
        /// </summary>
        /// <param name="userChanges"></param>
        /// <returns></returns>
        User Update(User userChanges);

        /// <summary>
        /// This method is used to update the profile information of the user
        /// </summary>
        /// <param name="userChanges"></param>
        /// <returns></returns>
        User UpdateProfile(User userChanges);

        /// <summary>
        /// This method checks if a user with given username exists or not
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        bool UserExists(string username);

        /// <summary>
        /// This method checks if a user with given email exists or not
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        bool EmailExists(string email);

        /// <summary>
        /// This method checks if a user with given contact exists or not
        /// </summary>
        /// <param name="contact"></param>
        /// <returns></returns>
        bool ContactExists(string contact);

        /// <summary>
        /// This method resets the password of a loged in user with old and new password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <param name="oldPassword"></param>
        /// <returns></returns>
        User ResetPassword(int userId, string password, string oldPassword);

        /// <summary>
        /// This method changes the password based on new password and token assigned by admin
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        User ChangePassword(string username, string password, string token);

        /// <summary>
        /// This is used to change password for user
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        User ChangePasswordForUser(string username, string password);

        /// <summary>
        /// This one is to initiate password recovery procedure with a security answer
        /// </summary>
        /// <param name="username"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        User ForgotPassword(string username, string answer);

        /// <summary>
        /// This method finds a user with username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        User FindWithUsername(string username);

        /// <summary>
        /// This method finds the status of the given user ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        int AccountStatus(int userId);

        /// <summary>
        /// This method counts the users of a given status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int StatusBasedCount(int status);

        /// <summary>
        /// This method sets the user role
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        User SetUserRole(int userId, int roleId);

        /// <summary>
        /// This method sets the user security key which is used for session token
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        User SetUserSecurityKey(User user);

        /// <summary>
        /// This methods counts the users based on different roles
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        int RoleBasedCount(string role);

        /// <summary>
        /// UpdateLocation method is used to update latitude and longitude for user's last recorded location
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <returns></returns>
        User UpdateLocation(int userId, double latitude, double longitude);

        /// <summary>
        /// UserCountWithStatusAndRole returns the count of users based on given status or role
        /// </summary>
        /// <param name="status"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        int UserCountWithStatusAndRole(int status = -1, int role = -1);

        /// <summary>
        /// DefaultUser method is used to create first user during setup.
        /// </summary>
        /// <returns></returns>
        User DefaultUser();
    }
}
