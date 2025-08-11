using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
namespace AuthenticationModule.Helpers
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

    public class RandomToken
    {
        private static Random random = new Random();
        public static string RandomString(int length = 6)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
