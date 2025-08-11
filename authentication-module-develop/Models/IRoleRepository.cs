using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IRoleRepository
    {
        /// <summary>
        /// This methods adds a new role
        /// </summary>
        /// <param name="roleTitle"></param>
        /// <returns></returns>
        Role Add(string roleTitle);

        /// <summary>
        /// This method is used to view a role object based on role ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Role View(int roleId);

        /// <summary>
        /// This method is used to get a role by Role Title
        /// </summary>
        /// <param name="roleTitle"></param>
        /// <returns></returns>
        Role GetByTitle(string roleTitle);

        /// <summary>
        /// This method returns the default role
        /// </summary>
        /// <returns></returns>
        Role Default();

        /// <summary>
        /// This method sets the default role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Role SetDefault(int roleId);

        /// <summary>
        /// This method lists all roles
        /// </summary>
        /// <returns></returns>
        IEnumerable<Role> List();

        /// <summary>
        /// This method lists all roles
        /// </summary>
        /// <returns></returns>
        IEnumerable<Role> Generate();

        /// <summary>
        /// This method is used to update an existing role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        Role Update(Role role);

        /// <summary>
        /// This method is used to delete an existing role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Role Delete(int roleId);
    }
}
