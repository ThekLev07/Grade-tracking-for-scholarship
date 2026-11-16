using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models.Advertising
{
    internal class DesktopAdService : IAdService
    {
        public void PreloadInterstitial()
        {
        }

        public bool TryShowInterstitial()
        {
            return false;
        }
    }
}
