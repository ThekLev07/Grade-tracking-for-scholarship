using Grade_tracking_for_scholarship.Services;
using Microsoft.Extensions.Logging;
using Grade_tracking_for_scholarship.Models;
using MyMauiApp;
using Supabase;
using Microsoft.AspNetCore.Components.Authorization;
#if ANDROID||IOS
using Plugin.AdMob;
#endif
namespace Grade_tracking_for_scholarship
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            //builder.Services.AddSingleton<ITemplateService, TemplateService>();
            builder.Services.AddSingleton<IProgramService, ProgramService>();
            builder.Services.AddSingleton<ISemesterService, SemesterService>();
            builder.Services.AddSingleton<ISubjectService, SubjectService>();
            builder.Services.AddSingleton<IRequirementService, RequirementService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IQuerryService, QuerryService>();

            builder.Services.AddAuthorizationCore();

            builder.Services.AddCascadingAuthenticationState();

            builder.Services.AddScoped<SupabaseAuthenticationStateProvider>();

            builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
                sp.GetRequiredService<SupabaseAuthenticationStateProvider>());

            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true,
                SessionHandler = new SessionPersistence()
            };

            builder.Services.AddSingleton(_ => new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options));
            builder.Services.AddSingleton<DataStorageService>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
#if ANDROID || IOS
builder.UseAdMob();
#endif
            return builder.Build();
        }
    }
}
