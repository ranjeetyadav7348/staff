using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLRoleRepository : IRoleRepository
    {
        public AppDbContext context { get; }
        public SQLRoleRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to submit a new record to database
        /// </summary>
        /// <param name="roleTitle"></param>
        /// <returns></returns>
        public Role Add(string roleTitle)
        {
            // Checking if role with same title exists or not
            var roles = context.Roles.Where(x => x.Title == roleTitle);
            if (roles.Count() > 0) {
                return null;
            }

            // Preparing role object
            Role role = new Role()
            {
                Title = roleTitle,
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now
            };

            // Adding record to database
            context.Roles.Add(role);

            // Saving database state
            context.SaveChanges();

            // Returning newly created record
            return role;
        }

        /// <summary>
        /// View method is used to get a specific record
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public Role View(int roleId)
        {
            // Getting and returning a specific record based on id
            return context.Roles.Find(roleId);
        }

        /// <summary>
        /// List method is used to get all records
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Role> List()
        {
            // Getting a returning all existing records
            return context.Roles;
        }

        /// <summary>
        /// Update method is used edit a specific record
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public Role Update(Role role)
        {
            // Getting a specific record with ID
            var temp = context.Roles.Find(role.Id);

            // Checking if record exists
            if (temp == null)
            {
                return null;
            }

            // Checking if update title is empty or not
            if (string.IsNullOrEmpty(role.Title)) {
                return null;
            }

            // Updating database with edited record
            role.UpdatedOn = DateTime.Now;
            context.Roles.Attach(role);
            context.Entry(role).Property(x => x.Title).IsModified = true;
            context.Entry(role).Property(x => x.UpdatedOn).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated record
            return role;
        }


        /// <summary>
        /// Delete method is used to remove a record from database based on its ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public Role Delete(int roleId)
        {
            // Getting a role based on its ID
            var role = context.Roles.Find(roleId);

            // Checking if the record exists
            if (role == null)
            {
                return null;
            }

            // Removing record from database
            context.Roles.Remove(role);

            // Saving database state
            context.SaveChanges();

            // Returning the deleted record
            return role;
        }


        /// <summary>
        /// Default method is used to get the default role
        /// </summary>
        /// <returns></returns>
        public Role Default()
        {
            // Getting the record where defalt status is ture
            var role = context.Roles.Where(x => x.Default == true);

            // Checking if any such record exists
            if (role.Count() <= 0) {
                return null;
            }

            // Getting the most recent record
            return role.Last();
        }


        /// <summary>
        /// SetDefault method is used to mark a given role as a default role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public Role SetDefault(int roleId)
        {
            // Getting all existing roles
            var roles = context.Roles;

            // Flag for a given role
            var roleExists = false;

            // Iterating through all roles
            foreach (var role in roles) {

                // Checking if a role exists
                if (role.Id == roleId) {
                    roleExists = true;
                }
            }

            // Returning null if role does not exist in database
            if (!roleExists) {
                return null;
            }

            // Iterating through all roles
            foreach (var role in roles) {

                // Setting the given role as a defult while marking all others as non default
                if (role.Id == roleId)
                {
                    role.Default = true;
                }
                else
                {
                    role.Default = false;
                }

                // Updating records in database
                context.Attach(role);
                context.Entry(role).Property(x => x.Default).IsModified = true;
            }

            // Saving database state
            context.SaveChanges();

            // Return the updated record
            return context.Roles.Find(roleId);
        }

        /// <summary>
        /// GetByTitle method is used to get a record by its title
        /// </summary>
        /// <param name="roleTitle"></param>
        /// <returns></returns>
        public Role GetByTitle(string roleTitle)
        {
            // Getting roles where title matches
            var roles = context.Roles.Where(x => x.Title == roleTitle);

            // Checking if any such record exists
            if (roles.Count() > 0) {

                // Returning the most recent record
                return roles.Last();
            }
            return null;
        }

        public IEnumerable<Role> Generate()
        {
            List<Role> roles = new List<Role>();
            roles.Add(new Role() { Title = "SuperAdmin" });
            roles.Add(new Role() {Title = "Admin"});
            roles.Add(new Role() {Title = "Restricted"});
            roles.Add(new Role() {Title = "Normal"});
            roles.Add(new Role() {Title = "Advanced"});
            

            // Preparing list of generated records
            List<Role> generated = new List<Role>();

            // Iterating over list of roles to be added
            foreach (var role in roles)
            {
                // Checking if a role already exists
                var existing = context.Roles.Where(x => x.Title == role.Title);

                // Skipping if a role already exists
                if (existing.Count() > 0)
                {
                    continue;
                }
                else
                {
                    // Preparing role object
                    Role newRole = new Role()
                    {
                        Title = role.Title,
                        CreatedOn = DateTime.Now,
                        UpdatedOn = DateTime.Now
                    };

                    // Adding role to generated records list
                    generated.Add(newRole);

                    // Adding role to database
                    context.Roles.Add(newRole);
                }
            }

            // Saving database state
            context.SaveChanges();

            var levelOneAgent = GetByTitle("Normal");
            if (levelOneAgent != null) {
                SetDefault(levelOneAgent.Id);
            }

            // Returning generated roles
            return generated;
        }
    }
}
