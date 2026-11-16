
#if ANDROID || IOS

using Plugin.AdMob;
using Plugin.AdMob.Services;
using System.Diagnostics;

namespace Grade_tracking_for_scholarship.Models.Advertising;

public sealed class MobileAdService : IAdService
{
    private readonly IInterstitialAdService _interstitial;
    public MobileAdService()
    {
        _interstitial = IPlatformApplication.Current.Services.GetRequiredService<IInterstitialAdService>();
    }

    public void PreloadInterstitial()
    {
        _interstitial.PrepareAd();
    }

    public bool TryShowInterstitial()
    {
        if (!_interstitial.IsAdLoaded)
        {
            _interstitial.PrepareAd();
            return false;
        }

        _interstitial.ShowAd();
        return true;
    }
}

#endif
