using System;
using System.Collections.Generic;
using System.Text;
using MVCFramework.Models;
using MVCFramework.DataObjects;

namespace MVCFramework.Views
{
    public class UserView : View<UserModel>
    {
        public UserView(UserModel model) : base(model) 
        {
        }

        public override void Update()
        {
            if (_model.Users.Count > 0)
                Console.Clear();
                Console.WriteLine("Lista de usaurios");
            foreach (User user in _model.Users)
            {
                Console.WriteLine("\t * " + user.Name + " " + user.Email + " " + user.ProneNumber);

            }
        }
    }
}
