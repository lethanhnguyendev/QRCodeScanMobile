using QRCodeScanMobile.Resx;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QRCodeScanMobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WellcomePage : ContentPage
    {
        public WellcomePage()
        {
            InitializeComponent();
            string language = Thread.CurrentThread.CurrentUICulture.Name;
         }

        private void picker_SelectedIndexChanged(object sender, EventArgs e)
        {
            CultureInfo language = new CultureInfo(picker.SelectedIndex == 0 ? "" : "vi-VN");
            Thread.CurrentThread.CurrentUICulture = language;
            AppResources.Culture = language;
            Application.Current.MainPage = new NavigationPage(new WellcomePage());


        }
    }
}