using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models.Data;

namespace AuthenticationModule.Models
{
    public class SQLUserRepository : IUserRepository
    {
        public AppDbContext context { get; }
        private static Random random = new Random();
        public SQLUserRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to register a new user to database
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User Add(User user, string password)
        {
            // Defining password hash and salt variables
            byte[] passwordHash, passwordSalt;

            // Creating password hash and salt
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            // Assiging hash and salt to the user
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            // Adding user to database
            context.Users.Add(user);

            // Saving database state
            context.SaveChanges();

            // returning the created user
            return user;
        }

        /// <summary>
        /// Authenticate method is used to login to the system
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User Authenticate(string username, string password)
        {
            // Getting the user based on username
            var user = context.Users.FirstOrDefault(x => x.Username == username);

            // Checking if username exists
            if (user == null)
                return null;

            // Verify password if it matches or not
            if (!VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                return null;

            // Return user record
            return user;
        }

        /// <summary>
        /// ResetPassword method is used to change password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <param name="oldPassword"></param>
        /// <returns></returns>
        public User ResetPassword(int userId, string password, string oldPassword)
        {
            // Get user record
            var user = context.Users.FirstOrDefault(x => x.Id == userId);

            // Verify old password
            if (!VerifyPassword(oldPassword, user.PasswordHash, user.PasswordSalt))
                return null;

            // Generate new password hash and salt
            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            // Assinging new passowrd hash and salt to user object
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            // Updating user record in database
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.PasswordHash).IsModified = true;
            context.Entry(user).Property(x => x.PasswordSalt).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated user
            return user;
        }

        /// <summary>
        /// ForgotPassword methos is used to submit a forgotten password request
        /// </summary>
        /// <param name="username"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public User ForgotPassword(string username, string answer)
        {
            // Getting record where username matches security answer
            var user = context.Users.Where(x => x.Username == username && x.SecurityAnswer == answer);

            // Checking if record exists
            if (user == null)
            {
                return null;
            }

            if (user.Count() <= 0) {
                return null;
            }

            // Returning the record
            return user.First();
        }

        /// <summary>
        /// AccountStatus method is used to check the status of an account
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public int AccountStatus(int userId)
        {
            // Getting the user based on its ID
            var user = context.Users.Find(userId);

            // Checking if user exists
            if (user == null)
            {
                return -1;
            }

            // Returning status of the record
            return user.Status;
        }

        /// <summary>
        /// ChangePassword method is used to finally recover forgotten password after admin approval
        /// </summary>
        /// <param name="username"></param>
        /// <param name="token"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User ChangePassword(string username, string token, string password)
        {
            //Get user from database.
            var user = context.Users.FirstOrDefault(x => x.Username == username);

            // Checking if user exists or not
            if (user == null)
                return null;

            // Verifying token
            if (!VerifyPassword(token, user.PasswordHash, user.PasswordSalt))
                return null;

            // Generating new hash and salt for password
            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            // Assigning new hash and salt to user
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            // Updating record in database
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.PasswordHash).IsModified = true;
            context.Entry(user).Property(x => x.PasswordSalt).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated record
            return user;
        }

        /// <summary>
        /// ChangePasswordForUSer method is used to directly assign new password to user without old password
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User ChangePasswordForUser(string username, string password)
        {
            // Getting user record based on username
            var user = context.Users.FirstOrDefault(x => x.Username == username);

            // Checking if record exists
            if (user == null)
                return null;

            // Generating new hash and salt for password
            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            // Assigning new hash and password to record
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            // Updaing record in database
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.PasswordHash).IsModified = true;
            context.Entry(user).Property(x => x.PasswordSalt).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated record
            return user;
        }


        /// <summary>
        /// VerifyPassword method is used to check if a given password generates the same hash and salt as saved ones
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordHash"></param>
        /// <param name="passwordSalt"></param>
        /// <returns></returns>
        private bool VerifyPassword(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt))
            {
                // Create hash using password salt.
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

                // Loop through the byte array
                for (int i = 0; i < computedHash.Length; i++)
                {
                    // if mismatch
                    if (computedHash[i] != passwordHash[i]) return false; 
                }
            }

            //if no mismatches.
            return true; 
        }


        /// <summary>
        /// CreatePasswordHash method is used to generate passowrd hash and salt from a given password string
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordHash"></param>
        /// <param name="passwordSalt"></param>
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            // Generating new passoword hash and salt
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }


        /// <summary>
        /// UserExists method is used to check if a user exists or not based on username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool UserExists(string username)
        {
            // Checking if user user exists based on username
            if (context.Users.Any(x => x.Username == username))
                return true;
            return false;
        }

        /// <summary>
        /// EmailExists method is used to check if Email is already in use or not
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool EmailExists(string email)
        {
            // Checking if email exists in database
            if (context.Users.Any(x => x.Email == email))
                return true;
            return false;
        }

        /// <summary>
        /// ContactExists metho is used to check if contact exists in database or not
        /// </summary>
        /// <param name="contact"></param>
        /// <returns></returns>
        public bool ContactExists(string contact)
        {
            // Checking if contact exists in database or not
            if (context.Users.Any(x => x.Contact == contact))
                return true;
            return false;
        }

        /// <summary>
        /// Delete method is used to remove a record from database based on ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User Delete(int id)
        {
            // Getting user with ID
            User user = context.Users.Find(id);

            // Checking if user exists in database
            if (user != null)
            {
                // Removing user from database
                context.Users.Remove(user);

                // Saving database state
                context.SaveChanges();
            }

            // Returning deleted user
            return user;
        }

        /// <summary>
        /// GetUser method is used to get a user with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User GetUser(int id)
        {
            // Getting and returning user based on its ID
            return context.Users.Find(id);
        }


        /// <summary>
        /// GetUsersByRange method is used to get multiple users with array of IDs
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IEnumerable<User> GetUsersByRange(int[] ids)
        {
            // Preparing list of users
            List<User> users = new List<User>();

            // Checking of IDs exist in array
            if( ids.Length >= 1 ){

                // Getting users list based on array of IDs
                var tempUsers = context.Users.Where(x => Array.IndexOf(ids, x.Id) > -1);

                // Checking if any user accounts were returned
                if(tempUsers.Count() <= 0){
                    return users;
                }else if(tempUsers.Count() != ids.Length ){
                    return users;
                }

                // Changing list to enumerable object of user accounts
                users = tempUsers.ToList();

                // Returning accounts
                return users;
            }else{
                return users;
            }
        }

        /// <summary>
        /// FindWithUsername method is used to get an account with username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public User FindWithUsername(string username)
        {
            // Getting user account with username
            var  users = context.Users.Where(x=>x.Username == username);

            // Checking if account exists
            if (users.Count() > 0) {

                // Returning account
                return users.First();
            }
            return null;
        }

        /// <summary>
        /// GetUsers method is used to filter the user accounts based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<User> GetUsers(int page, int pageSize, string searchString, string searchBy, string orderBy, string sortOrder, int status)
        {
            // Getting all users
            var users = context.Users.Where(x=>x.Id > 0);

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

            // Checking default value of status
            if (status > 0)
            {
                // Filtering accounts based on given status
                users = users.Where(user => user.Status == status);
            }else{
                users = users.Where(user => user.Status > -1);
            }

            // Checking if a search query is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                // Filtering accounts based on given search criterion
                if (searchBy == "Name") {
                    users = users.Where(user => user.Name.Contains(searchString));
                }
                else if (searchBy == "Email")
                {
                    users = users.Where(user => user.Email.Contains(searchString));
                }
                else if(searchBy == "Username") {
                    users = users.Where(user => user.Username.Contains(searchString));
                }
                else if(searchBy == "Gender") {
                    users = users.Where(user => user.Gender == searchString);
                }
                else if (searchBy == "Contact")
                {
                    users = users.Where(user => user.Contact.Contains(searchString));
                }
                else if(searchBy == "SocialSecurityNumber") {
                    users = users.Where(user => user.SocialSecurityNumber.Contains(searchString));
                }
                else if (searchBy == "DateOfBirth")
                {
                    users = users.Where(user => user.DateOfBirth.Equals(searchString));
                }
                else if (searchBy == "Address")
                {
                    users = users.Where(user => user.Address.Contains(searchString));
                }
                else if (searchBy == "Role")
                {
                    users = users.Where(user => user.Role == searchString);
                }

            }

            // Applying sort order based on given sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        users = users.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        users = users.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Name":
                        users = users.OrderByDescending(x => x.Name);
                        break;
                    case "Status":
                        users = users.OrderByDescending(x => x.Status);
                        break;
                    case "Email":
                        users = users.OrderByDescending(x => x.Email);
                        break;
                    case "Username":
                        users = users.OrderByDescending(x => x.Username);
                        break;
                    case "Gender":
                        users = users.OrderByDescending(x => x.Gender);
                        break;
                    case "SocialSecurityNumber":
                        users = users.OrderByDescending(x => x.SecurityAnswer);
                        break;
                    case "Contact":
                        users = users.OrderByDescending(x => x.Contact);
                        break;
                    default:
                        users = users.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        users = users.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        users = users.OrderBy(x => x.CreatedOn);
                        break;
                    case "Name":
                        users = users.OrderBy(x => x.Name);
                        break;
                    case "Status":
                        users = users.OrderBy(x => x.Status);
                        break;
                    case "Email":
                        users = users.OrderBy(x => x.Email);
                        break;
                    case "Username":
                        users = users.OrderBy(x => x.Username);
                        break;
                    case "Gender":
                        users = users.OrderBy(x => x.Gender);
                        break;
                    case "SocialSecurityNumber":
                        users = users.OrderBy(x => x.SecurityAnswer);
                        break;
                    case "Contact":
                        users = users.OrderBy(x => x.Contact);
                        break;
                    default:
                        users = users.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            users = users.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning filtered accounts
            return users;
        }

        /// <summary>
        /// Update method is used to change account details
        /// </summary>
        /// <param name="userChanges"></param>
        /// <returns></returns>
        public User Update(User userChanges)
        {
            // Gettting user account based on ID
            var user = context.Users.Find(userChanges.Id);

            // Checking if user account exists
            if (user == null) {
                return null;
            }

            // Flags for changes
            bool changeName = false;
            bool changeGender = false;
            bool changeRemarks = false;
            bool changeStatus = false;
            bool changeImage = false;

            // Checking and applying if name is changed
            if (user.Name != userChanges.Name) {
                user.Name = userChanges.Name;
                changeName = true;
            }

            // Checking and applying if gender is changed
            if (user.Gender != userChanges.Gender)
            {
                user.Gender = userChanges.Gender;
                changeGender = true;
            }

            // Checking and applying if remarks are given
            if (user.Remarks != userChanges.Remarks)
            {
                user.Remarks = userChanges.Remarks;
                changeRemarks = true;
            }

            // Checking and applying if image is changed is changed
            if (user.ImagePath != userChanges.ImagePath)
            {
                user.ImagePath = userChanges.ImagePath;
                changeImage = true;
            }

            // Checking and applying if account status is changed
            if (user.Status != userChanges.Status)
            {
                user.Status = userChanges.Status;
                changeStatus = true;
            }

            // Applying chagnes to database
            var changedUser = context.Users.Attach(user);
            context.Entry(user).Property(x=>x.Name).IsModified = changeName;
            context.Entry(user).Property(x=>x.Remarks).IsModified = changeRemarks;
            context.Entry(user).Property(x=>x.Gender).IsModified = changeGender;
            context.Entry(user).Property(x=>x.ImagePath).IsModified = changeImage;
            context.Entry(user).Property(x=>x.Status).IsModified = changeStatus;

            // Saving database state
            context.SaveChanges();

            // Returning updated user
            return user;
        }

        /// <summary>
        /// UpdateProfile method is used to updated public profile information
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public User UpdateProfile(User user)
        {
            // Applying changes to a user account
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Name).IsModified = true;
            context.Entry(user).Property(x => x.ImagePath).IsModified = true;
            context.Entry(user).Property(x => x.Gender).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated account
            return user;
        }


        /// <summary>
        /// SetUSerRole method is used to assign a new role to user account
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public User SetUserRole(int userId, int roleId)
        {
            // Get user account based on ID
            var user = context.Users.Find(userId);

            // Checking if user exists
            if (user == null) {
                return null;
            }

            // Getting role based on role ID
            var role = context.Roles.Find(roleId);

            // Checking if role exists
            if (role == null) {
                return null;
            }

            // Assinging role to user account
            user.Role = role.Title;
            user.RoleId = role.Id;

            // Updating user account in database
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Role).IsModified = true;
            context.Entry(user).Property(x => x.RoleId).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated account
            return user;
        }

        /// <summary>
        /// SecurityQuestion method is used to get the security of a user account based on username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public string SecurityQuestion(string username)
        {
            // Getting user account based on username
            var user = context.Users.Where(x => x.Username == username);

            // Checking if account exists
            if (user == null) {
                return null;
            }

            if (user.Count() <= 0)
            {
                return null;
            }

            // Getting and returning security question of user account
            return user.First().SecurityQuestion;
        }


        /// <summary>
        /// StatusBasedCount method is used to do accounting of users based on status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int StatusBasedCount(int status)
        {
            // Getting and returning total count of user accounts based on status
            return context.Users.Count(x => x.Status == status);
        }

        /// <summary>
        /// RoleBasedCount method is used to do accounting of users based on roles
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public int RoleBasedCount(string role)
        {
            // Getting and returning total count or user accounts based on roles
            return context.Users.Count(x => x.Role == role);
        }

        /// <summary>
        /// UpdateLocation method is used to update latitude and longitude for user's last recorded location
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <returns></returns>
        public User UpdateLocation(int userId, double latitude, double longitude) {
            // Get user account based on ID
            var user = context.Users.Find(userId);

            // Checking if user exists
            if (user == null)
            {
                return null;
            }

            // Updating latitude and longitude
            user.Latitude = (float)latitude;
            user.Longitude = (float)longitude;

            // Updating user account in database
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Latitude).IsModified = true;
            context.Entry(user).Property(x => x.Longitude).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated account
            return user;
        }

        /// <summary>
        /// SetUserSecurityKey method is used to assign the session key to the user to logout multiple connections
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public User SetUserSecurityKey(User user)
        {
            // Updating user account in database
            user.Token = "";
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.EncryptedKey).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated account
            return user;
        }

        /// <summary>
        /// SetUserSecurityKey method is used to assign the session key to the user to logout multiple connections
        /// </summary>
        /// <returns></returns>
        public User DefaultUser()
        {
            var exists = FindWithUsername("super");
            if (exists == null)
            {
                // Creating a default user
                var superAdmin = new User()
                {
                    Username = "super",
                    Name = "Super Admin",
                    Contact = "+923210011223",
                    Email = "superadmin@s3tel.com",
                    Gender = "Male",
                    Terms = "accepted",
                    SecurityQuestion = "Have you read terms and conditions of a site?",
                    SecurityAnswer = "alsdhflahuieiajdhfkahksfaljkshdjahsdjkfhakjsdhakjsdf",
                    Address = "",
                    ImagePath = "",
                    CreatedOn = DateTime.Now,
                    UpdatedOn = DateTime.Now,
                    Status = (int)AppStatus.ACTIVE,
                    EncryptedKey = "",
                    ActivityStatus = 0,
                    Role = "SuperAdmin",
                    RoleId = 1,
                    Token = ""
                };

                Add(superAdmin, "Admin");
                // Returning new account
                return superAdmin;
            }
            else {
                return null;
            }
        }

        /// <summary>
        /// UserCountWithStatusAndRole method is used for accounting purposes
        /// </summary>
        /// <param name="status"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        public int UserCountWithStatusAndRole(int status = -1, int role = -1)
        {
            // Getting all existing users
            var users = context.Users.Where(x => x.Id > 0);

            // Filtering if a status is given
            if (status > 0) {
                users = users.Where(x => x.Status == status);
            }

            // Filtering if a role is given
            if (role > 0) {
                users = users.Where(x => x.RoleId == role);
            }

            return users.Count();
        }
    }
}
