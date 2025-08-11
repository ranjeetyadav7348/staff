using System;
using System.Collections.Generic;
using System.Linq;

namespace ChatModule.Models
{
    public class SQLConnectionRepository : IConnectionRepository
    {
        public AppDbContext context { get; }

        public SQLConnectionRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// ConnectionExists method checks if a connection record exists for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ConnectionExists(int userId)
        {
            if (context.Connections.Any<Connection>(x => x.UserId == userId))
            {
                return true;
            }
            return false;
        }


        /// <summary>
        /// CreateConnection method is used to add a connection record for a user or updates the existing
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public Connection CreateConnection(int userId, string connectionString)
        {
            Connection conn;
            if (ConnectionExists(userId))
            {
                conn = new Connection();
                var connections = context.Connections.Where(x=>x.UserId == userId);
                foreach (var connection in connections)
                {
                    conn = connection;
                }

                conn = new Connection() { Id = conn.Id, UserId = userId, ConnectionString = connectionString, Connected = true };
                context.Entry(conn).Property(x => x.Connected).IsModified = true;
                context.Entry(conn).Property(x => x.ConnectionString).IsModified = true;
                context.SaveChanges();
            }
            else
            {
                conn = new Connection() { UserId = userId, ConnectionString = connectionString, Connected = true };
                context.Connections.Add(conn);
                context.SaveChanges();
            }
            return conn;
        }

        /// <summary>
        /// Delete connection string method is used to remove a connection record for a user
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public Connection Delete(string connectionString)
        {
            Connection conn = context.Connections.FirstOrDefault(x => x.ConnectionString == connectionString);
            conn.Connected = false;
            context.Connections.Attach(conn);
            context.Entry(conn).Property(x => x.ConnectionString).IsModified = true;
            context.Entry(conn).Property(x => x.Connected).IsModified = true;
            context.SaveChanges();
            return conn;
        }

        /// <summary>
        /// DeleteByUser method is used to remove a connection record based on user id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Connection DeleteByUser(int id)
        {
            var conn = context.Connections.Where(x => x.UserId == id);
            if (conn.Count() <= 0) {
                return null;
            }
            Connection connection = conn.First();
            context.Connections.Remove(connection);
            context.SaveChanges();
            return connection;
        }

        /// <summary>
        /// GetConnection method is used to get a record based on its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Connection GetConnection(int id)
        {
            return context.Connections.Find(id);
        }

        /// <summary>
        /// GetConnections method is used to filter connection records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Connection> GetConnections(int page, int pageSize, string searchString, string searchBy, string orderBy, string sortOrder, int status)
        {
            var connections = context.Connections.Where(x => x.Id > 0);
            if (page <= 0)
            {
                page = 1;
            }
            if (pageSize <= 0)
            {
                pageSize = 20;
            }
            if (status == 1)
            {
                connections = connections.Where(x => x.Connected == true);
            }
            else if( status == 2 )
            {
                connections = connections.Where(x => x.Connected == false);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "UserId")
                {
                    connections = connections.Where(x => x.UserId == Int32.Parse(searchString));
                }
            }

            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        connections = connections.OrderByDescending(x => x.Id);
                        break;
                    
                    default:
                        connections = connections.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        connections = connections.OrderBy(x => x.Id);
                        break;
                    default:
                        connections = connections.OrderBy(x => x.Id);
                        break;
                }
            }
            connections = connections.Skip((page - 1) * pageSize).Take(pageSize);
            return connections;
        }

        /// <summary>
        /// Update method is used to edit a connection record
        /// </summary>
        /// <param name="connectionChanges"></param>
        /// <returns></returns>
        public Connection Update(Connection connectionChanges)
        {
            context.Connections.Attach(connectionChanges);
            context.Entry(connectionChanges).Property(x => x.UserId).IsModified = true;
            context.Entry(connectionChanges).Property(x => x.ConnectionString).IsModified = true;
            context.Entry(connectionChanges).Property(x => x.Connected).IsModified = true;
            context.SaveChanges();
            return connectionChanges;
        }

        /// <summary>
        /// GetConnectionByUser method is used to get connection record by user Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Connection GetConnectionByUser(int userId)
        {
            var conn = context.Connections.Where(x => x.UserId == userId);
            if (conn.Count() <= 0)
            {
                return null;
            }
            Connection connection = conn.First();
            return connection;
        }
    }
}
