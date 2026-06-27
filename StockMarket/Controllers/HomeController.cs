using StockMarket.Services;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace StockMarket.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        [Authorize]
        public ActionResult Dashboard()
        {
            return View();
        }

        [Authorize]
        public ActionResult AiAdvisor()
        {
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [Authorize]
        public async Task<JsonResult> AskAiAdvisor(string symbol, string prompt)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                symbol = "AAPL";
            }

            if (string.IsNullOrWhiteSpace(prompt))
            {
                return Json(new
                {
                    success = false,
                    message = "Pyetja nuk duhet të jetë bosh."
                });
            }

            var groqService = new GroqService();
            var answer = await groqService.AskAsync(symbol, prompt);

            return Json(new
            {
                success = true,
                message = answer
            }, JsonRequestBehavior.AllowGet);
        }
    }
}