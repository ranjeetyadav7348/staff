using System;
using Microsoft.AspNetCore.Mvc;

namespace FilesAndMediaModule.Helpers
{
    public class ErrorBuilder
    {
        public ErrorBuilder()
        {
        }

        public static ClientErrorData Build(string errorMessage)
        {
            var error = new ClientErrorData()
            {
                Title = errorMessage,
                Link = ""
            };
            return error;
        }
    }
}
