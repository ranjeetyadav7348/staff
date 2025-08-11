using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLQuestionRepository : IQuestionRepository
    {
        public AppDbContext context { get; }
        public SQLQuestionRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to submit a question to database
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        public Question Add(Question question)
        {
            // Checking if a question with the same statement already exists or not
            var questions = context.Questions.Where(x => x.Statement == question.Statement);
            if (questions.Count() > 0) {
                return null;
            }

            // Setting question status as pending
            question.Status = (int)AppStatus.PENDING;

            // Adding record to database
            context.Questions.Add(question);

            // Saving database state
            context.SaveChanges();

            // Returning newly created record
            return question;
        }


        /// <summary>
        /// Delete method is used to remove a record based on its ID
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Question Delete(int Id)
        {
            // Getting a record based on its ID
            var deletedQuestion = context.Questions.Find(Id);

            // Checking if record exists
            if(deletedQuestion != null){

                // Removing the record
                context.Questions.Remove(deletedQuestion);

                // Saving database state
                context.SaveChanges();
            }

            // Returning deleted record
            return deletedQuestion;
        }


        /// <summary>
        /// Edit method is used to update a given record
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        public Question Edit(Question question)
        {
            // Updating a given record in database
            context.Questions.Attach(question);
            context.Entry(question).Property(x => x.Statement).IsModified = true;
            context.Entry(question).Property(x => x.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated record
            return question;
        }


        /// <summary>
        /// List method is used to filter the records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Question> List(int page, int pageSize, string searchString, string orderBy, string sortOrder, int status)
        {
            // Getting all records
            var questions = context.Questions.Where(q => q.Id > 0);

            // Checking default value of page 
            if ( page == 0) {
                page = 1;
            }

            // Checking default value of page size
            if (pageSize == 0)
            {
                pageSize = 20;
            }

            // Checking for defualt value of status
            if (status > 0 ){

                // Filtering records based on status
                questions = context.Questions.Where(q => q.Status == status);
            }else{
                questions = context.Questions.Where(q => q.Status > -1);
            }


            // Checking if a search query is given
            if (!string.IsNullOrEmpty(searchString)) {

                // Filter search query based on search criterion
                questions = questions.Where(q => q.Statement.Contains(searchString));
            }


            // Applying sort order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        questions = questions.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        questions = questions.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "CreatedBy":
                        questions = questions.OrderByDescending(x => x.CreatedBy);
                        break;
                    case "Status":
                        questions = questions.OrderByDescending(x => x.Status);
                        break;
                    default:
                        questions = questions.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else {
                switch (orderBy)
                {
                    case "Id":
                        questions = questions.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        questions = questions.OrderBy(x => x.CreatedOn);
                        break;
                    case "CreatedBy":
                        questions = questions.OrderBy(x => x.CreatedBy);
                        break;
                    case "Status":
                        questions = questions.OrderBy(x => x.Status);
                        break;
                    default:
                        questions = questions.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            questions = questions.Skip((page-1)*pageSize).Take(pageSize);

            // Returning filtered records
            return questions;
        }

        public IEnumerable<Question> ListByCreator(int creator)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// View method is used to get a specific record
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Question View(int Id)
        {
            // Getting and returning a record based on its ID
            return context.Questions.Find(Id);
        }

        /// <summary>
        /// StatusBasedQuestions method is used to get the count of questions based on a status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int StatusBasedQuestions(int status)
        {
            // Getting and returning count of records based on status
            return context.Questions.Count(x => x.Status == status);
        }

        /// <summary>
        /// Update method is used to edit a specific record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public Question Update(int id, int status)
        {
            // Getting a record by its ID
            var question = context.Questions.Find(id);

            // Checking if record exists
            if (question == null) {
                return null;
            }

            // Changing status of the question
            question.Status = status;

            // Updating record in database
            context.Questions.Attach(question);
            context.Entry(question).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            // Saving database status
            context.SaveChanges();

            // Returning updated record
            return question;
        }

        /// <summary>
        /// Get method is used to get activated records
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Question> Get()
        {
            // Getting all records where status is active
            var questions = context.Questions.Where(x => x.Status == (int)AppStatus.ACTIVE);

            // Returning all records
            return questions;
        }
    }
}
