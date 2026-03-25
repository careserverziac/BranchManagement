using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BranchManagement.Controllers
{
    public class HomeController : Controller
    {
       

        public ActionResult Contact()
        {
           
            return View();
        }
        public ActionResult BranchManagement()
        {

            return View();
        }
        public ActionResult Features()
        {
            return View();
        }

        public ActionResult Solutions()
        {
            return View();
        }
    }
}