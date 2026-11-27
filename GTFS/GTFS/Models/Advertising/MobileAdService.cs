
#if ANDROID || IOS

using Plugin.AdMob;
using Plugin.AdMob.Services;
using System.Diagnostics;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;


namespace Grade_tracking_for_scholarship.Models.Advertising;

public sealed class MobileAdService : IAdService
{
        private IAuthService Auth { get; set; }
    private readonly IInterstitialAdService _interstitial;

            private readonly IQuerryService querryService;

    public MobileAdService(IAuthService inAuth)
    {
        _interstitial = IPlatformApplication.Current.Services.GetRequiredService<IInterstitialAdService>();
        Auth = inAuth;
    }

    public override void PreloadInterstitial()
    {
        _interstitial.PrepareAd();
    }

    public override async Task<bool> TryShowInterstitial()
    {

    if(await Auth.IsPremiumUser()){
        return false;
    }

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
