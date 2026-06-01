using CMP175_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CMP175_Project.Controllers
{
    public class UserController : Controller
    {
        LanguageCenterDataContext db = new LanguageCenterDataContext();
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(FormCollection collection)
        {
            var email = collection["email"];
            var password = collection["password"];
            var user = db.Users.SingleOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["UserName"] = user.FullName;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View();
            }
        }

        public void Logout()
        {
        }

        public ActionResult Register()
        {
            return View();
        }
    }
}