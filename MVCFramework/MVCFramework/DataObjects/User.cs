using System;
using System.Collections.Generic;
using System.Text;

namespace MVCFramework.DataObjects
{
    public class User
    {
        private string _name;
        private string _email;
        private string _phoneNumber;

       
        public string Name => _name;  // getter mas setter en una sola linea
        public string Email => _email;    // igual
        public string ProneNumber => _phoneNumber;  // igual


        public User (string name, string email, string phoneNumber)
        {
            this._name = name;
            this._email = email;
            this._phoneNumber = phoneNumber;
        }

    }
}
