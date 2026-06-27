using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using StockMarket.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StockMarket.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private ApplicationUserManager _userManager;

        public AdminController()
        {
        }

        public AdminController(ApplicationUserManager userManager)
        {
            UserManager = userManager;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Users()
        {
            var users = UserManager.Users.ToList();

            var model = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                model.Add(new UserManagementViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = UserManager.GetRoles(user.Id).ToList()
                });
            }

            return View(model);
        }
    }
}