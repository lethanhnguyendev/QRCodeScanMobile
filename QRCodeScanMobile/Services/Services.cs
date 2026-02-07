using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Microsoft.AppCenter;
using Newtonsoft.Json;
using OfficeOpenXml;
using QRCodeScanMobile.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Security.Cryptography;

namespace QRCodeScanMobile.Services
{
    public static class Services
    {

        public static string CreateRandomID()
        {
            return DateTime.Now.ToString("ddhm") + (new Random()).Next(111, 999); 
        }         

        public static bool SaveTolocal(Item item)
        {
            if (item != null && !string.IsNullOrEmpty(item.id))
            {
                string json_content = JsonConvert.SerializeObject(item);
                string filepath = Path.Combine(FileSystem.CacheDirectory, item.id + ".json"); 
                File.WriteAllText(filepath, json_content); 
                if (File.Exists(filepath))
                {
                    return true; 
                }
            }
            return false;
        }

        public static List<Item> LoadFromLocal()
        {
            List<Item> items = new List<Item>();

            string[] files = Directory.GetFiles(FileSystem.CacheDirectory);
            foreach (var filepath in files)
            {
                try
                {
                    string json_content = File.ReadAllText(filepath);
                    if (!String.IsNullOrEmpty(json_content))
                    {
                        Item thietbi = JsonConvert.DeserializeObject<Item>(json_content);
                        items.Add(thietbi);
                    }
                }
                catch (Exception)
                {
                    continue;
                }
            }
            return items;
        }

        public static bool DeleteFromlocal(Item item)
        {
            if (item != null && !string.IsNullOrEmpty(item.id))
            {
                string filepath = Path.Combine(FileSystem.CacheDirectory, item.id + ".json");
                File.Delete(filepath);
                if (File.Exists(filepath) == false)
                {
                    return true;
                }
            }
            return false;
        }
         

        public static async void Grandpermision()
        {
            var a = await Permissions.RequestAsync<Permissions.Camera>();
            var c = await Permissions.RequestAsync<Permissions.Vibrate>();
            var d = await Permissions.RequestAsync<Permissions.NetworkState>();
       }


        public static async Task<PermissionStatus> Checkpermision()
        {
            var a = await Permissions.CheckStatusAsync<Permissions.Camera>();
            var d = await Permissions.CheckStatusAsync<Permissions.NetworkState>();

            return a;

         }


        public static async void ReportServiceAsync(List<Item> dsitem  )
        {
            
            dsitem = dsitem.OrderBy(x=>x.Time).ToList();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var excel = package.Workbook.Worksheets.Add("REPORT");
                int rowstart = 3;
                int rowi;
                excel.Cells[rowstart, 1].Value = "No";
                excel.Cells[rowstart, 2].Value = "Date";
                excel.Cells[rowstart, 3].Value = "Barcode";
                excel.Cells[rowstart, 4].Value = "Name";
                excel.Cells[rowstart, 5].Value = "Amount";
                excel.Cells[rowstart, 6].Value = "Person";

                excel.Cells[rowstart, 1, rowstart, 6].Style.Font.Bold = true;

                rowi = rowstart + 1;
                foreach (var item in dsitem)
                {
                     
                        excel.Cells[rowi, 1].Value = dsitem.IndexOf(item) + 1;
                        excel.Cells[rowi, 2].Value = item.Time.ToString("dd/MM/yyyy HH:mm:ss");
                        excel.Cells[rowi, 3].Value = item.BarCode;
                        excel.Cells[rowi, 4].Value = item.ItemName;
                        excel.Cells[rowi, 5].Value = item.Amount;
                        excel.Cells[rowi, 6].Value = item.UserName;

                    rowi++;
                }
                excel.Columns.AutoFit();  
                string filepath = Path.Combine(FileSystem.CacheDirectory, $"Report-{DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss")}.xlsx");
                package.SaveAs(filepath); 
                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = "Export Report",
                    File = new ShareFile(filepath)
                });


               
            }

        }

         

        #region appcenter
        private static void CallApp_Center()
        {
            try
            {
                 AppCenter.LogLevel = LogLevel.Verbose;
                // AppCenter.SetCountryCode("vn");
                 
                 AppCenter.Start("android=1facfab0-f513-4216-9229-7514c2992d32;" +
                 "uwp=1facfab0-f513-4216-9229-7514c2992d32;" +
                 "ios=1facfab0-f513-4216-9229-7514c2992d32;" +
                 "macos=1facfab0-f513-4216-9229-7514c2992d32;",
                 typeof(Analytics), typeof(Crashes));
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex); 
            } 
        }


        public static void TrachEvent_App_Center( string action)
        {

            try
            {

                var hieu = DeviceInfo.Manufacturer; 
                var typee = DeviceInfo.Idiom.ToString();
                var version = DeviceInfo.VersionString;
                var model = DeviceInfo.Model; 
                var name = DeviceInfo.Name; 
                string device = $"{typee}. Android {version}. Model: {model}. Name: {name}"; 
                CallApp_Center();
                Analytics.TrackEvent(action,
                    new Dictionary<string, string>{{ hieu,device}
                });
                 

            }
            catch (Exception ex)
            { 
                Crashes.TrackError(ex);
            }
        }
        #endregion





        





    }
}
