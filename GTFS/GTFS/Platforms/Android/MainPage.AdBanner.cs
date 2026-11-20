using System;
using System.Collections.Generic;
using System.Text;
using Plugin.AdMob;

namespace Grade_tracking_for_scholarship
{
    public partial class MainPage
    {
        partial void InitializeBanner()
        {
            BannerHost.Content = new BannerAd();
        }
        partial void HideAdSingleton()
        {
            BannerHost.IsVisible = false;
        }
        partial void ShowAdSingleton()
        {
            BannerHost.IsVisible = true;
        }

    }
}
