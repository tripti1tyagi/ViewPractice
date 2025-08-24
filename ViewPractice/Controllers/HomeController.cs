using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ViewPractice.Models;


namespace ViewPractice.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
      /*  public ActionResult Index()
        {
            var data = employeeInfo();
            return View(data);
        }

        private Employee employeeInfo()
        {
            return new Employee()
            {
                Id = 1,
                Name = "qwerty",
                Age = 18
            };
        }
        
        public ActionResult mySharedView()
        {
            return View();
        }
        public ActionResult IndexVD()
        {
            List<string> numbers = new List<string>();
            for (int i = 0; i < 5; i++)
            {
                numbers.Add($"Item {i}");
            }

            ViewData["Numbers"] = numbers;

            return View();
        }
        */
      public ActionResult Index1()
        {
            TempData["myKey"] = "This is TempData";
            return View();
        }
        public ActionResult Index2()
        {
            ViewBag.MyKey = TempData.Peek("myKey");
            
            return View();
        }
        public ActionResult Index3()
        {
            ViewBag.MyKey = TempData["myKey"];
            return View();
        }
        public ActionResult FormDemo()
        {
            return View();
        }


    }
}