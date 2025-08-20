using QL_Sach_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QL_Sach_Web.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index(string search = "")
        {
            MyDBContext db = new MyDBContext();
            List<SACH> sachs = db.SACH.Where(s => s.TenSach.Contains(search)).ToList();
            ViewBag.Search = search;
            return View(sachs);
        }
        public ActionResult SelectCatories(string id)
        {
            MyDBContext db = new MyDBContext();
            List<SACH> sachs = db.SACH.Where(s => s.MaTheLoai == id).ToList();
            return View("Index", sachs);
        }

        public ActionResult SortByPrice(string id)
        {
            MyDBContext db = new MyDBContext();
            List<SACH> sachs = db.SACH.ToList();
            if (id == "1")
            {
                sachs = sachs.OrderBy(s => s.GiaBan).ToList();
            }
            else
            {
                sachs = sachs.OrderByDescending(s => s.GiaBan).ToList();
            }
            return View("Index", sachs);
        }
        public ActionResult Paging(string id)
        {
            MyDBContext db = new MyDBContext();
            List<SACH> sachs = db.SACH.ToList();
            int page = 1;
            if (id != null)
            {
                page = int.Parse(id);
            }
            int pageSize = 5;
            int maxPage = sachs.Count / pageSize + (sachs.Count % pageSize == 0 ? 0 : 1);
            ViewBag.MaxPage = maxPage;
            sachs = sachs.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.Page = page;
            return View("Index", sachs);
        }
        public ActionResult Detail(string id)
        {
            MyDBContext db = new MyDBContext();
            SACH sachs = db.SACH.Where(row => row.MaSach == id).FirstOrDefault();
            return View(sachs);

        }
        



    }
}