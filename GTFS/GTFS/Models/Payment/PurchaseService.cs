using System;
using System.Collections.Generic;
using System.Text;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Plugin.InAppBilling;


namespace Grade_tracking_for_scholarship.Models.Payment
{
    public class PurchaseService
    {

        private const string ProductId = "remove_ads";
        private readonly IAuthService authService;
        public PurchaseService(IAuthService authService)
        {
            this.authService = authService;
        }
        public async Task<bool> PurchaseRemoveAdsAsync()
        {
            var billing = CrossInAppBilling.Current;

            try
            {
                if (!await billing.ConnectAsync())
                {
                    throw new Exception();
                }
                var purchase = await billing.PurchaseAsync( ProductId,ItemType.InAppPurchase);

                if (purchase?.State != PurchaseState.Purchased)
                {
                    throw new Exception();
                }

                await billing.FinalizePurchaseAsync([purchase.TransactionIdentifier]);
                await authService.SetUserType(UserType.PREMIUM);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                await billing.DisconnectAsync();
            }
        }
    }
}
