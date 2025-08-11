using System;
using System.Collections.Generic;
using CallsModule.Helpers;

namespace CallsModule.Models
{
    public interface IAttendeeRepository
    {
        /// <summary>
        /// Add method is used to create a new record whenever someone is a participant of a call
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        Attendee Add(Attendee call);

        /// <summary>
        /// View method is used to get a specific record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Attendee View(int id);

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
        IEnumerable<Attendee> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Update method is used to edit existing record
        /// </summary>
        /// <param name="call"></param>
        /// <returns></returns>
        Attendee Update(Attendee call);

        /// <summary>
        /// Delete method is used to remove an existing record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Attendee Delete(int id);

        /// <summary>
        /// DeleteBefore method is used to remove existing record from database before a given call id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Attendee> DeleteBeforeCallId(int id);

        /// <summary>
        /// DeleteBefore method is used to soft delete existing record from database before a given call id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Attendee> SoftDeleteAll(int userId);

        /// <summary>
        /// SoftDeleteRange method is used to soft delete existing record from database with given call ids
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<Attendee> SoftDeleteRange(int[] Ids, int userId);

        /// <summary>
        /// GetByCall method is used to get all attendees of a call
        /// </summary>
        /// <param name="callId"></param>
        /// <returns></returns>
        Attendee[] GetByCall(int callId);

        /// <summary>
        /// GetByUser method is used to get all call records of a user
        /// </summary>
        /// <param name="attendeeId"></param>
        /// <returns></returns>
        Attendee[] GetByUser(int attendeeId);

        /// <summary>
        /// Progress method is used to update call proress status
        /// </summary>
        /// <param name="attendeeId"></param>
        /// <param name="progressStatus"></param>
        /// <returns></returns>
        Attendee Progress(int attendeeId, int progressStatus);
        Attendee IntercomProgress(int callId, int userId, int progressStatus);
    }
}
