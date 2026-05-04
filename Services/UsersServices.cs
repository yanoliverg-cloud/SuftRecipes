using System.Data;

namespace Services
{
    public class UsersServices 
    {
        public Repository.UsersRepository _usersRepository = new Repository.UsersRepository();

        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }

        
        private UsersServices(string name, string login, string password, string email)
        {
            this.Name = name;
            this.Login = login;
            this.Password = password;
            this.Email = email;
        }

        //public DataTable GetUsers()
        //{
        //    return _usersRepository this.Name;
        //}

    }
}
