using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamSync.Shared.Database;
using TeamSync.Shared.Models;

namespace TeamSync.Shared.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService()
        {
            _context = new AppDbContext();
        }

        public bool Register(string username, string password, string nickname)
        {
            if (_context.Users.Any(u => u.Username == username))
                return false;

            var user = new User
            {
                Username = username,
                Nickname = nickname,
                IsOnline = false,
                LastSeen = DateTime.Now
            };

            user.SetPassword(password);

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        public User Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user != null && user.CheckPassword(password))
            {
                user.IsOnline = true;
                user.LastSeen = DateTime.Now;
                _context.SaveChanges();
                return user;
            }

            return null;
        }

        public void Logout(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.IsOnline = false;
                user.LastSeen = DateTime.Now;
                _context.SaveChanges();
            }
        }
    }
}