using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models.Advertising
{
    public abstract class IAdService
    {
        public abstract void PreloadInterstitial();

        public abstract Task<bool> TryShowInterstitial();

        public async Task CompleteActionWithAd(Task task)
    {
            await task;

        TryShowInterstitial();
    }
}
}
