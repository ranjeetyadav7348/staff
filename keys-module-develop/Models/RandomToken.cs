using System;
using System.Linq;

namespace KeysModule.Models
{
    public class RandomToken
    {
        private static Random random = new Random();
        public static string RandomString(int length = 16)
        {
            const string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
