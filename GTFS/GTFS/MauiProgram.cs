using Grade_tracking_for_scholarship.Services;
using Microsoft.Extensions.Logging;
using Grade_tracking_for_scholarship.Models;
using MyMauiApp;
using Supabase;
using Microsoft.AspNetCore.Components.Authorization;
#if ANDROID||IOS
using Plugin.AdMob;
#endif
using Grade_tracking_for_scholarship.Models.Advertising;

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
#if DEBUG
#else
#if ANDROID
AdConfig.UseTestAdUnitIds = true;
AdConfig.DefaultBannerAdUnitId =
    "ca-app-pub-9571767593891055/6674051021";

AdConfig.DefaultInterstitialAdUnitId =
    "ca-app-pub-9571767593891055/3635010055";
#elif IOS
AdConfig.UseTestAdUnitIds = true;
AdConfig.DefaultBannerAdUnitId =
    "ca-app-pub-9571767593891055/2063228881";

AdConfig.DefaultInterstitialAdUnitId =
    "ca-app-pub-9571767593891055/2130356699";
#endif
#endif

builder.UseAdMob();

builder.Services.AddSingleton<
    IAdService,
    MobileAdService>();
#else

            builder.Services.AddSingleton<
                IAdService,
                DesktopAdService>();

#endif
//#if WINDOWS
//            var mauiWindow = Application.Current!.Windows[0];

//            var nativeWindow =
//                (Microsoft.UI.Xaml.Window)
//                mauiWindow.Handler!.PlatformView;

//#endif


            return builder.Build();
        }
    }
}
