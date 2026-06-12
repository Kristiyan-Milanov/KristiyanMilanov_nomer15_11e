using Recepts.Controllers;
using Recepts.Data;
using Recepts.Data.Model;

namespace Recepts
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using MyContext context = new MyContext();

            UserController userController = new UserController(context);

            while (true)
            {
                Console.WriteLine("1. Show all users");
                Console.WriteLine("2. Add user");
                Console.WriteLine("3. Update user");
                Console.WriteLine("4. Delete user");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (var user in userController.GetAll())
                        {
                            Console.WriteLine($"{user.Id}. {user.FirstName} -{user.LastName} -{user.Age} {user.Username} -{user.Password} - {user.Email}");
                        }
                        break;

                    case "2":
                        User newUser = new User();

                        Console.Write("First name: ");
                        newUser.FirstName = Console.ReadLine();

                        Console.Write("Last name: ");
                        newUser.LastName = Console.ReadLine();

                        Console.Write("Age: ");
                        newUser.Age = int.Parse(Console.ReadLine());

                        Console.Write("Username: ");
                        newUser.Username = Console.ReadLine();

                        Console.Write("Password: ");
                        newUser.Password = Console.ReadLine();

                        Console.Write("Email: ");
                        newUser.Email = Console.ReadLine();

                        userController.Add(newUser);
                        Console.WriteLine("User added.");
                        break;

                    case "3":
                        Console.Write("User id: ");
                        int updateId = int.Parse(Console.ReadLine());

                        User updatedUser = new User();
                        updatedUser.Id = updateId;

                        Console.Write("First name: ");
                        updatedUser.FirstName = Console.ReadLine();

                        Console.Write("Last name: ");
                        updatedUser.LastName = Console.ReadLine();

                        Console.Write("Age: ");
                        updatedUser.Age = int.Parse(Console.ReadLine());

                        Console.Write("Username: ");
                        updatedUser.Username = Console.ReadLine();

                        Console.Write("Password: ");
                        updatedUser.Password = Console.ReadLine();

                        Console.Write("Email: ");
                        updatedUser.Email = Console.ReadLine();

                        userController.Update(updatedUser);
                        Console.WriteLine("User updated.");
                        break;

                    case "4":
                        Console.Write("User id: ");
                        int deleteId = int.Parse(Console.ReadLine());

                        userController.Delete(deleteId);
                        Console.WriteLine("User deleted.");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine();
            }
        }

    }
    }
