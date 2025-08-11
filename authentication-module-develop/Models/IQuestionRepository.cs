using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IQuestionRepository
    {
        /// <summary>
        /// This method is a filter for questions to return questions based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Question> List(int page = 1, int pageSize = 20, string searchString = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// This method adds a new question to the system
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        Question Add(Question question);

        /// <summary>
        /// This method edits the existing question
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        Question Edit(Question question);

        /// <summary>
        /// This method changes the status of a given question
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Question Update(int id, int status);


        /// <summary>
        /// This method deletes an existing question
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Question Delete(int id);

        /// <summary>
        /// This method is to view a specific question with question ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Question View(int id);

        /// <summary>
        /// This method returns the question created by a specific user
        /// </summary>
        /// <param name="creator"></param>
        /// <returns></returns>
        IEnumerable<Question> ListByCreator(int creator);

        /// <summary>
        /// This method returns the active questions
        /// </summary>
        /// <returns></returns>
        IEnumerable<Question> Get();

        /// <summary>
        /// This method returns the count of questions based on the given status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int StatusBasedQuestions(int status);
    }
}
