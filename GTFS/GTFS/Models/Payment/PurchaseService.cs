using System;
using System.Collections.Generic;
using System.Text;

using Plugin.InAppBilling;


namespace Grade_tracking_for_scholarship.Models.Payment
{
    public class PurchaseService
    {
        private const string ProductId = "remove_ads";

        public async Task<bool> PurchaseRemoveAdsAsync()
        {
            var billing = CrossInAppBilling.Current;

            try
            {
                if (!await billing.ConnectAsync())
                {
                    return false;
                }
                var purchase = await billing.PurchaseAsync( ProductId,ItemType.InAppPurchase);

                if (purchase?.State != PurchaseState.Purchased)
                {
                    return false;
                }

                await billing.FinalizePurchaseAsync([purchase.TransactionIdentifier]);
                //TODO 
                //Successful transaction

                return true;
            }
            catch (InAppBillingPurchaseException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return false;
            }
            finally
            {
                await billing.DisconnectAsync();
            }
        }
    }
}
