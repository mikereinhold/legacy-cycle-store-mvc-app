using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


using AdventureWorks.Models;
using AdventureWorks.Business;
using System.IO;
using Microsoft.AspNetCore.Mvc;




namespace AdventureWorks.Controllers
{
    public class SiteLayoutController : Controller
    {
        public ActionResult HeaderLayout()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            return View(Header);
        }

        public ActionResult FooterLayout()
        {
            SiteLayoutModel Footer = new SiteLayoutModel();
            Footer.ProductCategories = CategoryManager.GetMainCategories();
            return View(Footer);
        }

        public ActionResult ContentLayout()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            Header.ProductCategories = CategoryManager.GetMainCategories();
            return View(Header);
        }
    }
}
