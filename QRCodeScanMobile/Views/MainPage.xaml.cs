using Plugin.SimpleAudioPlayer;
using QRCodeScanMobile.Models;
using QRCodeScanMobile.Resx;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;
using QRCodeScanMobile.Services;
using Microsoft.AppCenter.Crashes;

namespace QRCodeScanMobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            
            string username = Preferences.Get("username", "");
            txtusername.Text = username;
            Checkpermisstion();
        }

        private async void btnscan_Clicked(object sender, EventArgs e)
        {
            try
            {
                Services.Services.Grandpermision();
                 var permisstion = await Services.Services.Checkpermision();
                 if (permisstion == PermissionStatus.Granted)
                {
                    var options = new MobileBarcodeScanningOptions
                    {
                        AutoRotate = false,
                        TryHarder = true,
                    };
                    var scanPage = new ZXingScannerPage(options);
                    await Navigation.PushModalAsync(scanPage);


                    scanPage.OnScanResult += (result) =>
                    {
                        // Stop scanning
                        scanPage.IsScanning = false;

                        // Pop the page and show the result
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            //Phát âm thanh và rung
                            ISimpleAudioPlayer player = Plugin.SimpleAudioPlayer.CrossSimpleAudioPlayer.Current;
                            player.Load("beep.mp3");
                            player.Play();
                            Vibration.Vibrate();
                            await Navigation.PopModalAsync();
                            txtidqrcode.Text = result.Text;


                            Services.Services.TrachEvent_App_Center("Scan");

                        });
                    };
                }  


                
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private async void btnsave_Clicked(object sender, EventArgs e)
        {
            try
            {
                var networkAccess = Connectivity.NetworkAccess;
                if (networkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("", AppResources.Internetrequestnotice, "OK");
                    return;
                }

                if (Isvaild() == false)
                {
                    var ask = await DisplayAlert("",AppResources.AskVaild,"OK","CANCEL");
                    if (ask == false)
                    {
                        return;
                    }
                } 
                Item item = new Item
                {
                    id = Services.Services.CreateRandomID(),
                    BarCode = txtidqrcode.Text,
                    ItemName = txtitemname.Text,
                    Time = DateTime.Now,
                    UserName = txtusername.Text,
                    Amount = txtamount.Text 
                }; 
                var issaved = Services.Services.SaveTolocal(item);
                if (issaved)
                { 
                    ISimpleAudioPlayer player = Plugin.SimpleAudioPlayer.CrossSimpleAudioPlayer.Current;
                    player.Load("done.mp3");
                    player.Play();
                    txtidqrcode.Text = "";
                    txtitemname.Text = "";
                    txtamount.Text = "1";
                    Services.Services.TrachEvent_App_Center("AddItem");

                }

                var ds = Services.Services.LoadFromLocal();
                if (ds.Count % 10 == 0)
                {
                    Services.AdmobServiecs.LoadRewardAdmob();
                }


            }
            catch (Exception ex)
            {
                  await DisplayAlert("", ex.Message, "OK", "CANCEL");
                Crashes.TrackError(ex);
            } 
        }

        private void btnenglish_Clicked(object sender, EventArgs e)
        {
            //Đoạn code để hiển thị tiếng việt
            ReloadLanguage("");
        }

        private void btnvietnam_Clicked(object sender, EventArgs e)
        {
            //Đoạn code để hiển thị tiếng việt
            ReloadLanguage("vi-VN");
        }
         
        private async void ReloadLanguage( string languagecode)
        {
            try
            {
                Services.Services.TrachEvent_App_Center("Loadlanguage_"+languagecode); 
                Preferences.Set("language", languagecode);
                CultureInfo language = new CultureInfo(languagecode);
                Thread.CurrentThread.CurrentUICulture = language;
                AppResources.Culture = language;
                App.Current.MainPage = new MainPage();
            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message,"OK");
                Crashes.TrackError(ex);
            } 
        }  
         
        bool Isvaild()
        {
            if (!string.IsNullOrEmpty(txtidqrcode.Text) &&
                !string.IsNullOrEmpty(txtitemname.Text) &&
                !string.IsNullOrEmpty(txtamount.Text)
                )
            {
                return true; 
            }
            return false;
        }
         
        private  void LoaddingItem()
        {
            try
            { 
                var ds = Services.Services.LoadFromLocal();
                ds = ds.OrderByDescending(p => p.Time).ToList();
                collectiondsitem.ItemsSource = ds;
                lblcountitems.Text = AppResources.CountItems + $" {ds.Count}"; 
                Services.AdmobServiecs.LoadInterstitialAdmob(); 
               
            }
            catch (Exception ex )
            {
                Crashes.TrackError(ex);
            }
        }
        

      
 
        private async void btndeleteall_Clicked(object sender, EventArgs e)
        {
            try
            {
                var ds = Services.Services.LoadFromLocal();

                if (ds.Count == 0)
                {
                    return;
                }

                var ask = await DisplayAlert("", AppResources.AskDeleteAll, "OK", "CANCEL");
                if (ask==true)
                {
                    foreach (var item in ds)
                    {
                        Services.Services.DeleteFromlocal(item);
                    }
                    LoaddingItem();
                    ISimpleAudioPlayer player = Plugin.SimpleAudioPlayer.CrossSimpleAudioPlayer.Current;
                    player.Load("done.mp3");
                    player.Play();
                }
                

            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }

        private async void btnexportexcel_Clicked(object sender, EventArgs e)
        {
            try
            {
                

                var ds = Services.Services.LoadFromLocal();
                if (ds.Count == 0)
                {
                    return;
                }
                Services.Services.ReportServiceAsync(ds);
                Services.Services.TrachEvent_App_Center("Export");

            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }

        private async void txtusername_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Preferences.Set("username", txtusername.Text);
            }
            catch (Exception ex)
            { 
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }

        private async void collectiondsitem_Tap(object sender, DevExpress.XamarinForms.CollectionView.CollectionViewGestureEventArgs e)
        {
            try
            {
                Item item = (Item)(e.Item); 
                 if (item != null)
                {
                    bool xacnhan = await DisplayAlert("", AppResources.AskDelete, "OK", "CANCEL");
                    if (xacnhan == true)
                    {
                        bool isdeleted = Services.Services.DeleteFromlocal(item);
                        if (isdeleted)
                        {
                            LoaddingItem();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }

        private void TabView_SelectionChanged(object sender, TabSelectionChangedEventArgs e)
        {
            if (tabviewmain.SelectedIndex==1)
            {
                LoaddingItem();
            }
        }

        private async void SimpleButtonWebsite_Clicked(object sender, EventArgs e)
        {
            try
            {
                await Browser.OpenAsync("https://www.nguyenlethanh.com");
                Services.Services.TrachEvent_App_Center("ClickWebsite");

            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }


        private async void SimpleButtonGoogleplay_Clicked(object sender, EventArgs e)
        {
            try
            {
                await Browser.OpenAsync("https://play.google.com/store/apps/dev?id=7763192101289353574");
                Services.Services.TrachEvent_App_Center("ClickCHPLayChanel");

            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }


        private async void Checkpermisstion()
        {
            try
            {
                var resurle = await Services.Services.Checkpermision();
                if (resurle == PermissionStatus.Granted)
                {
                    lblcamerapermisition.TextColor = Color.Blue;
                }
                else
                {
                    lblcamerapermisition.TextColor = Color.Red;
                }
               


                var networkAccess = Connectivity.NetworkAccess;

                if (networkAccess == NetworkAccess.Internet)
                {
                    lblinternetpermisstion.TextColor = Color.Blue;
                }
                else
                {
                    lblinternetpermisstion.TextColor = Color.Red;
                }
                lblcamerapermisition.Text = resurle.ToString();
                lblinternetpermisstion.Text = networkAccess.ToString();

            }
            catch (Exception ex)
            {
                await DisplayAlert("", ex.Message, "OK");
                Crashes.TrackError(ex);
            }
        }


        private void SimpleButtonPermisitionInfor_Clicked(object sender, EventArgs e)
        {
            Services.Services.Grandpermision();
            Checkpermisstion();
        }
    }
}