using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models.Advertising
{
    internal class DesktopAdService : IAdService
    {
        

        public override void PreloadInterstitial()
        {
        }

        public override Task<bool> TryShowInterstitial()
        {
            return Task.FromResult(false);
        }

    }
}
