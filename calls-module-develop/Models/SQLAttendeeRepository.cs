using System;
using System.Collections.Generic;
using System.Linq;
using CallsModule.Helpers;

namespace CallsModule.Models
{
    public class SQLAttendeeRepository : IAttendeeRepository
    {
        public AppDbContext context { get; }
        public SQLAttendeeRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a new record whenever someone is a participant of a call
        /// </summary>
        /// <param name="attendee"></param>
        /// <returns></returns>
        public Attendee Add(Attendee attendee)
        {
            context.Attendees.Add(attendee);
            context.SaveChanges();
            return attendee;
        }

        /// <summary>
        /// Delete method is used to remove an existing record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Attendee Delete(int id)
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
        public IEnumerable<Attendee> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Update method is used to edit existing record
        /// </summary>
        /// <param name="attendee"></param>
        /// <returns></returns>
        public Attendee Update(Attendee attendee)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// View method is used to get a specific record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Attendee View(int id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// GetByCall method is used to get all attendees of a call
        /// </summary>
        /// <param name="callId"></param>
        /// <returns></returns>
        public Attendee[] GetByCall(int callId)
        {
            var attendees = context.Attendees.Where(x => x.CallId == callId);
            if (attendees == null) {
                return null;
            }

            if (attendees.Count() <= 0) {
                return null;
            }

            return attendees.ToArray();
        }

        public Attendee[] GetByUser(int attendeeId)
        {
            var attendees = context.Attendees.Where(x => x.UserId == attendeeId && x.Status == (int) AppStatus.ACTIVE);
            if (attendees == null)
            {
                return null;
            }

            if (attendees.Count() <= 0)
            {
                return null;
            }

            return attendees.ToArray();
        }

        /// <summary>
        /// Progress method is used to update call progress
        /// </summary>
        /// <param name="attendeeId"></param>
        /// <param name="progressStatus"></param>
        /// <returns></returns>
        public Attendee Progress(int attendeeId, int progressStatus)
        {
            var attendee = context.Attendees.Find(attendeeId);

            if (attendee == null)
            {
                return null;
            }

            if (progressStatus == (int)CallProgress.MISSED || progressStatus == (int)CallProgress.RECEIVED)
            {
                var startTime = DateTime.Now;
                //var timeSpan = startTime.Subtract(attendee.StartedAt);
                attendee.RingDuration = 0;//timeSpan.Seconds;
                attendee.StartedAt = startTime;
                attendee.CallProgress = progressStatus;
            }
            else if (progressStatus == (int)CallProgress.BUSY || progressStatus == (int)CallProgress.CANCELLED)
            {
                var startTime = DateTime.Now;
                //var timeSpan = startTime.Subtract(attendee.StartedAt);
                attendee.RingDuration = 0;
                attendee.StartedAt = startTime;
                attendee.EndedAt = startTime;
                attendee.CallProgress = progressStatus;
            }
            else if(progressStatus == (int)CallProgress.ENDED)
            {
                var endTime = DateTime.Now;
                attendee.EndedAt = endTime;
                var timeSpan = attendee.EndedAt.Subtract(attendee.StartedAt);
                attendee.RingDuration = (Int32) timeSpan.TotalSeconds;
                attendee.CallProgress = progressStatus;
            }
            context.Attendees.Attach(attendee);
            context.Entry(attendee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return attendee;
        }

        public Attendee IntercomProgress(int callId, int userId, int progressStatus)
        {
            var attendees = context.Attendees.Where(x => x.CallId == callId && x.UserId == userId);

            if (attendees == null)
            {
                return null;
            }
            var attendee = new Attendee();
            if (attendees.Count() <= 0) {
                return null;
            }

            attendee = attendees.First();

            if (progressStatus == (int)CallProgress.MISSED || progressStatus == (int)CallProgress.RECEIVED)
            {
                var startTime = DateTime.Now;
                //var timeSpan = startTime.Subtract(attendee.StartedAt);
                attendee.RingDuration = 0;//timeSpan.Seconds;
                attendee.StartedAt = startTime;
                attendee.CallProgress = progressStatus;
            }
            else if (progressStatus == (int)CallProgress.BUSY || progressStatus == (int)CallProgress.CANCELLED)
            {
                var startTime = DateTime.Now;
                //var timeSpan = startTime.Subtract(attendee.StartedAt);
                attendee.RingDuration = 0;// timeSpan.Seconds;
                attendee.StartedAt = startTime;
                attendee.EndedAt = startTime;
                attendee.CallProgress = progressStatus;
            }
            else if (progressStatus == (int)CallProgress.ENDED)
            {
                var endTime = DateTime.Now;
                attendee.EndedAt = endTime;
                var timeSpan = attendee.EndedAt.Subtract(attendee.StartedAt);
                attendee.RingDuration = (Int32)timeSpan.TotalSeconds;
                attendee.CallProgress = progressStatus;
            }
            context.Attendees.Attach(attendee);
            context.Entry(attendee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return attendee;
        }

        public IEnumerable<Attendee> DeleteBeforeCallId(int id)
        {
            var attendees = context.Attendees.Where(x => x.CallId <= id);
            context.Attendees.RemoveRange(attendees);
            context.SaveChanges();
            return attendees;
        }

        public IEnumerable<Attendee> SoftDeleteAll(int userId)
        {
            var attendees = context.Attendees.Where(x => x.UserId == userId);
            foreach (Attendee attendee in attendees) {
                attendee.Status = (int)AppStatus.DELETED;
            }
            context.Attendees.AttachRange(attendees);
            foreach (Attendee attendee in attendees)
            {
                context.Entry(attendee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            context.SaveChanges();
            return attendees;
        }

        public IEnumerable<Attendee> SoftDeleteRange(int[] Ids, int userId)
        {
            var attendees = context.Attendees.Where(x => Ids.Contains(x.CallId) && x.UserId == userId);
            foreach (Attendee attendee in attendees)
            {
                attendee.Status = (int)AppStatus.DELETED;
            }
            context.Attendees.AttachRange(attendees);
            foreach (Attendee attendee in attendees)
            {
                context.Entry(attendee).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            context.SaveChanges();
            return attendees;
        }
    }   
}