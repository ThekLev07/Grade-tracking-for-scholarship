using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Supabase;

namespace Grade_tracking_for_scholarship.Services
{
    public class SupabaseAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly Client _supabaseClient;

        public SupabaseAuthenticationStateProvider(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            await _supabaseClient.InitializeAsync();

            var user = _supabaseClient.Auth.CurrentUser;

            if (user is null || string.IsNullOrEmpty(user.Id))
            {
                return new AuthenticationState(
                    new ClaimsPrincipal(new ClaimsIdentity())
                );
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };

            var identity = new ClaimsIdentity(claims, "Supabase");
            var principal = new ClaimsPrincipal(identity);

            return new AuthenticationState(principal);
        }

        // Login vagy logout után meghívjuk
        public async Task RefreshAuthenticationStateAsync()
        {
            var state = await GetAuthenticationStateAsync();

            NotifyAuthenticationStateChanged(
                Task.FromResult(state)
            );
        }
    }
}