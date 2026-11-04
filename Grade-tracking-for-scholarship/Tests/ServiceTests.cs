using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Abstractions;
using MyMauiApp;
using Supabase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
    [TestClass]
    public class ServiceTests
    {
        string TestEmail = "a.b@a";
        string TestPassword = "123123";

        private IAuthService UserService;

        [TestMethod]
        public async Task LoginTest()
        {
            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true,
                SessionHandler = new SessionPersistence()
            };

            Supabase.Client client = new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options);
            UserService = new AuthService(client);
            Assert.IsNotNull(UserService, "UserService was null");
            var session = await UserService.LoginAsync(TestEmail, TestPassword);
            Assert.IsNotNull(session,"Session was null");
        }


    }
}
