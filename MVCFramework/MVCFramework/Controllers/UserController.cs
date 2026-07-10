using System;
using System.Collections.Generic;
using System.Text;
using MVCFramework.DataObjects;
using MVCFramework.Models;

namespace MVCFramework.Controllers
{
    public class UserController : Controller<UserModel>
    {
        public UserController(UserModel model) : base(model)
        {
        }

        public void AddUser(User user)
        {
            this._model.AddUser(user);
        }

        public void RemoveLastUser()
        {
            this._model.RemoveLastUser(); // elimina el último usuario de la lista
        }
    }
}
