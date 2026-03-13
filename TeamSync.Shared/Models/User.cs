using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamSync.Shared.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Nickname { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }

        public User()
        {
            Username = string.Empty;
            PasswordHash = string.Empty;
            Nickname = string.Empty;
        }

        public void SetPassword(string password)
        {
            PasswordHash = PasswordHelper.HashPassword(password);
        }

        public bool CheckPassword(string password)
        {
            return PasswordHelper.VerifyPassword(password, PasswordHash);
        }
    }
}