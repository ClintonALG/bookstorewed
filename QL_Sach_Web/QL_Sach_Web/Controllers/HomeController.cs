using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QL_Sach_Web.Models;

namespace QL_Sach_Web.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            MyDBContext db = new MyDBContext();
            List<SACH> lss = db.SACH.ToList();
            var randomBooks = lss.OrderBy(r => Guid.NewGuid()).Take(4).ToList(); // Lấy 4 sách ngẫu nhiên
            return View(randomBooks);
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        
    }
}