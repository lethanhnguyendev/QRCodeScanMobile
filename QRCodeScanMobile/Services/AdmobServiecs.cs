using MarcTron.Plugin;
using MarcTron.Plugin.Controls;
using Microsoft.AppCenter.Crashes;
using QRCodeScanMobile.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QRCodeScanMobile.Services
{
    static class AdmobServiecs
    {
        public static void LoadInterstitialAdmob()
        {
            try
            {
                CrossMTAdmob.Current.LoadInterstitial("ca-app-pub-1502223777597187/2449736920");
                CrossMTAdmob.Current.OnInterstitialLoaded += Current_OnInterstitialLoaded;
            }
            catch (Exception ex)
            { 
                Crashes.TrackError(ex);
            } 
        }

        private static void Current_OnInterstitialLoaded(object sender, EventArgs e)
        {
            CrossMTAdmob.Current.ShowInterstitial();
            Services.TrachEvent_App_Center("loadAdsInterstitial"); 
        } 

        public static void LoadRewardAdmob()
        {
            try
            {
                CrossMTAdmob.Current.LoadRewarded("ca-app-pub-1502223777597187/6074175219");
                CrossMTAdmob.Current.OnRewardedLoaded += Current_OnRewardedLoaded; 
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            } 
        } 

        private static void Current_OnRewardedLoaded(object sender, EventArgs e)
        {
            CrossMTAdmob.Current.ShowRewarded();
            Services.TrachEvent_App_Center("loadAdsRewarde");
        }












    }
}
