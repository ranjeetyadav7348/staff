using System;
using System.Collections.Generic;
using System.Linq;

namespace CallsModule.Models
{
    public class SQLCallRepository : ICallRepository
    {
        public AppDbContext context { get; }
        public SQLCallRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a new call record whenever a call is made by someone
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        public Call Add(Call call)
        {
            context.Calls.Add(call);
            context.SaveChanges();
            return call;
        }

        /// <summary>
        /// Delete method is used to remove an existing record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Call Delete(int id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// List method is used to filter records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Call> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            return context.Calls;
        }

        /// <summary>
        /// Update method is used to edit existing record
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        public Call Update(Call call)
        {
            context.Calls.Attach(call);
            context.Entry(call).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return call;
        }

        /// <summary>
        /// View method is used to get a specific record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Call View(int id)
        {
            // Getting and returning a specific record based on id
            return context.Calls.Find(id);
        }

        public IEnumerable<Call> DeleteBefore(int id)
        {
            var calls = context.Calls.Where(x => x.Id < id);
            context.Calls.RemoveRange(calls);
            context.SaveChanges();
            return calls;
        }

        public int CallCounter(int type = -1, int isGroup = -1)
        {
            var calls = context.Calls.Where(x => x.Id > 0);
            if (type > 0) {
                calls = calls.Where(x => x.CallType == type);
            }

            if (isGroup == 1)
            {
                calls = calls.Where(x => x.IsGroupCall == false);
            }else if (isGroup == 2)
            {
                calls = calls.Where(x => x.IsGroupCall == true);
            }

            return calls.Count();
        }
    }
}
