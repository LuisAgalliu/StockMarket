using StockMarket.DTO;
using StockMarket.Services;
using System.Threading.Tasks;
using System.Web.Http;

namespace StockMarket.Controllers.Api
{
    [RoutePrefix("api/stocks")]
    public class StocksController : ApiController
    {
        private readonly StockDataService _stockService;

        public StocksController()
        {
            _stockService = new StockDataService();
        }

        [HttpGet]
        [Route("daily/{symbol}")]
        public async Task<IHttpActionResult> GetDaily(string symbol, string range = "1M")
        {
            var data = await _stockService.GetSeriesByRangeAsync(symbol, range);

            var response = new StockChartResponseDto
            {
                Symbol = symbol.ToUpper(),
                Points = data
            };

            return Ok(response);
        }
    }
}
