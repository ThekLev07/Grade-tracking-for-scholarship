using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class Users
    {
        public int Id { get; } = 0;
        public string Name { get; } = string.Empty;
        public UserType Type { get; } = UserType.NORMAL;

        public Users(int id, string name, UserType type)
        {

        }

        public static bool Register(string id, string name, UserType type)
        {
            return true;
        }

        public static Users Login( string name, string password)
        {
            return new Users(0, "Dummy", UserType.NORMAL);
        }
    }
}