using System.ComponentModel;

namespace Grade_tracking_for_scholarship
{
    public partial class MainPage : ContentPage
    {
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
            instance.HideAdSingleton();
        }
        public static void ShowAd()
        {
            instance.ShowAdSingleton();
        }
    }
}
