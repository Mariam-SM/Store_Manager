using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Statistics
{
    public class ProductStatistics
    {
        public int Total { get; set; }
        public int Available { get; set; }
        public int OutOfStock { get; set; }
        public int Discontinued { get; set; }
    }
}
