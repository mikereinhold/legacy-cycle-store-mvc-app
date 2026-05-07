using System;
using System.Web.Security;
using Microsoft.AspNetCore.Mvc;


namespace AdventureWorks.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Default()
        {
            ViewBag.BodyClass = "homepage";
            return View();
        }

        



    }
}
