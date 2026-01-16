using System;
using NivelAccesDate_DBFirst;

namespace ConsoleTestApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var userAccessor = new UserAccessor();
            var users = userAccessor.GetAllUsers();

            foreach (var user in users)
            {
                Console.WriteLine(user.username);
            }
        }
    }
}