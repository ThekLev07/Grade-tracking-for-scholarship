using System;
using System.Collections.Generic;
using System.Text;
using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public class UserService : IUserServices
    {
        public Users RegisterUser(string username, string password)
        {
            return new Users(0, "Dummy", UserType.NORMAL);
        }

        public Users LoginUser(string username, string password)
        {
            return RegisterUser(username, password);
        }
    }
}
