using System;
using System.Collections.Generic;
using System.Text;

namespace QRCodeScanMobile.Models
{
    public class Item
    {

        public string id { get; set; }
        public DateTime Time { get; set; }
        public string BarCode { get; set; }
        public string ItemName { get; set; }
        public string Amount { get; set; }
        public string UserName { get; set; }

    }
}
