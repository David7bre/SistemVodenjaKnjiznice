using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemVodenjaKnjiznice.Classes
{
    internal class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public User() { }

        public User(int userID, string username, string firstName, string lastName)
        {
            UserID = userID;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
        }
    }

    internal class Guest : User
    {
        public string Email { get; set; }
        public string Phone { get; set; }

        public Guest() { }

        public Guest(int userID, string username, string firstName, string lastName, string email, string phone)
            : base(userID, username, firstName, lastName)
        {
            Email = email;
            Phone = phone;
        }
    }

    internal class Librarian : User
    {
        public string RoleName { get; set; }

        public Librarian() { }

        public Librarian(int userID, string username, string firstName, string lastName, string roleName)
            : base(userID, username, firstName, lastName)
        {
            RoleName = roleName;
        }
    }
}
