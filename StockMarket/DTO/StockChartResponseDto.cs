using StockMarket.Models.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StockMarket.DTO
{
    public class StockChartResponseDto
    {
        public string Symbol { get; set; }
        public List<StockDailyPoint> Points { get; set; }
    }
}