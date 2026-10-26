using Grade_tracking_for_scholarship.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Services
{
    public interface IUserServices
    {
        public Users RegisterUser(string username, string password);
        public Users LoginUser(string username, string password);
    }
}
