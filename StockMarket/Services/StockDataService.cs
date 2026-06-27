using Newtonsoft.Json.Linq;
using StockMarket.Models.Stock;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace StockMarket.Services
{
    public class StockDataService
    {
        private readonly string _apiKey;

        public StockDataService()
        {
            _apiKey = ConfigurationManager.AppSettings["StockDataApiKey"];
        }

        public async Task<List<StockDailyPoint>> GetSeriesByRangeAsync(string symbol, string range)
        {
            var today = DateTime.UtcNow.Date;
            DateTime from;

            switch ((range ?? "1M").ToUpper())
            {
                case "1D":
                    from = today.AddDays(-3);
                    break;
                case "1W":
                    from = today.AddDays(-10);
                    break;
                case "1Y":
                    from = today.AddYears(-1);
                    break;
                case "1M":
                default:
                    from = today.AddMonths(-1);
                    break;
            }

            using (var client = new HttpClient())
            {
                var url =
                    $"https://api.stockdata.org/v1/data/eod?" +
                    $"symbols={symbol}&date_from={from:yyyy-MM-dd}&date_to={today:yyyy-MM-dd}&api_token={_apiKey}";

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);

                if (obj["data"] == null)
                    return new List<StockDailyPoint>();

                var result = new List<StockDailyPoint>();

                foreach (var item in obj["data"])
                {
                    result.Add(new StockDailyPoint
                    {
                        Date = item["date"]?.ToString(),
                        Open = decimal.Parse(item["open"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                        High = decimal.Parse(item["high"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                        Low = decimal.Parse(item["low"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                        Close = decimal.Parse(item["close"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                        Volume = long.Parse(item["volume"]?.ToString() ?? "0", CultureInfo.InvariantCulture)
                    });
                }

                return result
                    .Where(x => !string.IsNullOrWhiteSpace(x.Date))
                    .OrderBy(x => DateTime.Parse(x.Date))
                    .ToList();
            }
        }

        public async Task<List<StockDailyPoint>> GetDailySeriesAsync(string symbol)
        {
            return await GetSeriesByRangeAsync(symbol, "1M");
        }
    }
}