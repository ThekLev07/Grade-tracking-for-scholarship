using Supabase;
using Microsoft.Extensions.Logging;
using MyMauiApp;
using Grade_tracking_for_scholarship.Services;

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
            builder.Services.AddSingleton<ISubjectService, SubjectService>();
            builder.Services.AddSingleton<ICourseService, CourseService>();

            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };

            builder.Services.AddSingleton(_ => new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options));
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
