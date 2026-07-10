using System;
using MVCFramework.Controllers;

using MVCFramework.DataObjects;
using MVCFramework.Models;
using MVCFramework.Views;

class MainProgram
{
    private static void Main()
    {
        UserModel model = new UserModel();

        var userView = new UserView(model);

        var userController = new UserController(model);

        userController.AddUser(new User("John Smith", "John@example.com", "333-3333"));

        string command = "";

        while (command != "quit")
        {
            Console.WriteLine("\n--- Menú de Opciones ---");
            Console.WriteLine("Escribe 'add' para agregar, 'remove' para eliminar el último, o 'quit' para salir:");

            command = Console.ReadLine()?.ToLower().Trim();

            if (command == "add")
            {
                userController.AddUser(new User("Nuevo Usuario", "nuevo@example.com", "555-5555"));
            }
            else if (command == "remove")
            {
                userController.RemoveLastUser();
            }
            else if (command == "quit")
            {
                Console.WriteLine("Saliendo del programa...");
            }
            else
            {
                Console.WriteLine("Comando no reconocido. Intenta de nuevo.");
            }
        }
    }
}