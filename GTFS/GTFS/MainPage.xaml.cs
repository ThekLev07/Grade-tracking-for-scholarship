using System.ComponentModel;

namespace Grade_tracking_for_scholarship
{
    public partial class MainPage : ContentPage
    {
        public static bool ShowAds;
        static MainPage instance;
        public MainPage()
        {
            instance = this;
            InitializeComponent();
            InitializeBanner();
        }
        partial void InitializeBanner();
        partial void HideAdSingleton();
        partial void ShowAdSingleton();
        public static void HideAd()
        {
            ShowAds = false;
            System.Diagnostics.Debug.WriteLine(ShowAds);

            instance.HideAdSingleton();
        }
        public static void ShowAd()
        {
            ShowAds = true;
            System.Diagnostics.Debug.WriteLine(ShowAds);
            instance.ShowAdSingleton();
        }
    }
}
