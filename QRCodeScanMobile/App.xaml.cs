using QRCodeScanMobile.Resx;
using QRCodeScanMobile.Views;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QRCodeScanMobile
{
    public partial class App : Application
    {
        public App()
        {
            
            DevExpress.XamarinForms.Editors.Initializer.Init();
            DevExpress.XamarinForms.CollectionView.Initializer.Init();

            InitializeComponent(); 
            MainPage = new SplashScreenPage();
        }

        protected override async void OnStart()
        {
            await Task.Delay(5000); // Tạm dừng 3 giây để hiển thị splash screen   


 
            string languageremember =  Preferences.Get("language", "");  
            //Đoạn code để hiển thị tiếng việt
            CultureInfo language = new CultureInfo(languageremember);
            Thread.CurrentThread.CurrentUICulture = language;
            AppResources.Culture = language;


            Services.Services.TrachEvent_App_Center("Run");

            MainPage = new  MainPage() ;

        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
