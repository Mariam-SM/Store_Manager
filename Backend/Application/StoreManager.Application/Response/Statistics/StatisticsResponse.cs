using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Statistics
{
    public class StatisticsResponse
    {
        public ProductStatistics Products { get; set; } = new();
        public StatusChangeStatistics StatusChanges { get; set; } = new();
        public UserStatistics Users { get; set; } = new();
    }  

    
}
