using Services;
using Models;

namespace FinalProject
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //UsersServices _usersservices = new UsersServices();

            //List<Users> users = new List<Users>();

            //users = _usersservices.GetUsersFull();

            //foreach (Users user in users)
            //{
            //    Console.WriteLine(user.Email);
            //}


            //Console.WriteLine("Insert your Recipe:");

            //Console.WriteLine("Title");
            //string title = Console.ReadLine();

            //Console.WriteLine("Preparation Method");
            //string preparationMethod = Console.ReadLine();

            //Console.WriteLine("Preparation Time");
            //double preparationTime = double.Parse(Console.ReadLine());

            #region TOMÁS

            Favourites fav = new Favourites();

            fav.User = new Users();
            fav.Recipes = new Recipes();
            fav.Id = 1;
            fav.User.Id = 1;
            fav.Recipes.Id = 1;

            _FavSErvices.Add(fav);

            #endregion


        }
    }
}