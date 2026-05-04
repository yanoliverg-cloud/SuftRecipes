using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Users
    {
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }

        public Users(string name, string login, string password, string email, bool isAdmin)
        {
            this.Name = name;
            this.Login = login;
            this.Password = password;
            this.Email = email;
            this.IsAdmin = isAdmin;
        }

    }
}
