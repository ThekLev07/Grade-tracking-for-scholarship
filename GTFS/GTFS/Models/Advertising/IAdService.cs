using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models.Advertising
{
    public interface IAdService
    {
        void PreloadInterstitial();

        bool TryShowInterstitial();
    }
    public interface IAdBannerService
    {
        View? CreateBanner();
    }
}
