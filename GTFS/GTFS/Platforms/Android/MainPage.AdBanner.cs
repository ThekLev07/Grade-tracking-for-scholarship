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

            BannerHost.IsVisible = true;
        }
    }
}
