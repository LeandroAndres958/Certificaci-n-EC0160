using System;
using System.Collections.Generic;
using System.Text;
using MVCFramework.DataObjects;

namespace MVCFramework.Models
{
    public class UserModel : Model
    {
        private List<User> _users = new List<User>();
        public List<User> Users => _users; // getter de la lista de usuarios
        public void AddUser (User user)
        {
            this._users.Add(user);
            this.NotifyChanged(); // notifica a las vistas que el modelo ha cambiado
        }

        public void RemoveLastUser ( )
        {
            this._users.RemoveAt(this.Users.Count -1); // elimina el último usuario de la lista
            this.NotifyChanged(); // notifica a las vistas que el modelo ha cambiado
        }
    }
}
