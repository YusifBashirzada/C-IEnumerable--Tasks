using IEnumerable_Login.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IEnumerable_Login.Services
{
    public class UserServices
    {
        IEnumerable<User> _users { get; set; } = new List<User>();
        Dictionary<string, string> _signedUsers = new Dictionary<string, string>();
        public void Register(User user)
        {
            _users.Append(user);
            Console.WriteLine($"{user.Email} registered succesfully!");
        }

        public string Login(string email, string password)
        {
            Random random = new Random();
            var token = random.Next().ToString();
            _signedUsers.Add(email, token);
            return token;
        }

        public void LogOut(string token)
        {
            _signedUsers.Remove(token);
            Console.WriteLine("Logout!");
        }

        public void RateLimiting()
        {
            int limited = 0;

            
        }
    }
}

