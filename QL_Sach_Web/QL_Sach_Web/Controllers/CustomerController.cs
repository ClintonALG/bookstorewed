using QL_Sach_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Razor.Text;
using System.Web.Security;

namespace QL_Sach_Web.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Detail(string makhach)
        {
            MyDBContext db = new MyDBContext();
            KHACHHANG kh = db.KHACHHANG.Where(u=>u.MaKhach == makhach).FirstOrDefault();
            return View(kh);
        }
        public ActionResult ADD(string username)
        {
            MyDBContext db = new MyDBContext();

            // Lấy mã khách hàng cuối cùng (giả sử mã khách hàng là số tự động và tăng dần)
            var lastCustomer = db.KHACHHANG.OrderByDescending(k => k.MaKhach).FirstOrDefault();
            string nextMaKhach;

            // Lấy số từ mã khách hàng cuối cùng và tăng lên 1
            int lastNumber = Int32.Parse(lastCustomer.MaKhach.Substring(2));
            nextMaKhach = "KH" + (lastNumber + 1).ToString("D3"); // Đảm bảo là 3 chữ số

            var newCustomer = new KHACHHANG
            {
                MaKhach = nextMaKhach
            };
            return View(newCustomer);
        }
        [HttpPost]
        public ActionResult ADD(KHACHHANG kh)
        {
            MyDBContext db = new MyDBContext();

            // Thêm khách hàng mới vào bảng KHACHHANG
            db.KHACHHANG.Add(kh);
            db.SaveChanges();

            // Tạo tài khoản mới cho khách hàng
            TK_KHACHHANG tk = new TK_KHACHHANG();
            tk.UserName = Request.Cookies["auth"].Value;

            // Sắp xếp theo MaKhach để lấy bản ghi cuối cùng
            var lastKhach = db.KHACHHANG
                              .OrderByDescending(k => k.MaKhach) // Sắp xếp giảm dần
                              .FirstOrDefault(); // Lấy bản ghi đầu tiên sau khi sắp xếp

            if (lastKhach != null)
            {
                tk.MaKhach = lastKhach.MaKhach;
            }

            db.TK_KHACHHANG.Add(tk);
            db.SaveChanges();

            // Chuyển hướng đến trang đăng nhập
            return Redirect("/Home/Index");
        }

        public ActionResult Update(string makhach)
        {
            MyDBContext db = new MyDBContext();
            KHACHHANG kh = db.KHACHHANG.Where(u => u.MaKhach == makhach).FirstOrDefault();
            return View(kh);
        }
        [HttpPost]
        public ActionResult Update(KHACHHANG khach)
        {
            MyDBContext db = new MyDBContext();
            var makhach = khach.MaKhach;
            KHACHHANG kh = db.KHACHHANG.Where(k => k.MaKhach == khach.MaKhach).FirstOrDefault();

            if (kh != null)
            {
                kh.HoVaTen = khach.HoVaTen;
                kh.DChi = khach.DChi;
                kh.SDT = khach.SDT;
                kh.Email = khach.Email;

                db.SaveChanges();
            }
            return Redirect("/Home/Index");
        }

        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(TAIKHOAN user, string retypePassword)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (user.PassWord != retypePassword)
            {
                ModelState.AddModelError("retypePassword", "Passwords không khớp");
                return View();
            }

            MyDBContext db = new MyDBContext();
            TAIKHOAN myUser = db.TAIKHOAN.Where(u => u.UserName == user.UserName).FirstOrDefault();
            if (myUser != null)
            {
                ModelState.AddModelError("UserName", "Username đã tồn tại");
                return View();
            }

            myUser = new TAIKHOAN();
            myUser.UserName = user.UserName;
            myUser.PassWord = user.PassWord;
            myUser.RoleD = "KHÁCH HÀNG";
            db.TAIKHOAN.Add(myUser);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(TAIKHOAN acc)
        {
            if (acc != null)
            {
                MyDBContext db = new MyDBContext();
                db.GIOHANG.RemoveRange(db.GIOHANG);
                db.SaveChanges();
                TAIKHOAN tk = db.TAIKHOAN.Where(u=>u.UserName == acc.UserName).FirstOrDefault();
                if (tk != null)
                {
                    if (tk.PassWord == acc.PassWord)
                    {
                        string numroled = "0"; //admin
                        if (tk.RoleD == "KHÁCH HÀNG")
                            numroled = "1";
                        if(tk.RoleD == "NHÂN VIÊN")
                            numroled = "2";
                        HttpCookie authCookie = new HttpCookie("auth", tk.UserName);
                        FormsAuthentication.SetAuthCookie(tk.UserName, false);
                        HttpCookie roleCookie = new HttpCookie("role", numroled);
                        Response.Cookies.Add(authCookie);
                        Response.Cookies.Add(roleCookie);

                        return Redirect("/Home/Index");

                    }
                }
            }
            ModelState.AddModelError("Password", "Đăng nhập không thành công!!");
            return View();
        }
        public ActionResult Logout()
        {
            HttpCookie authCookie = new HttpCookie("auth");
            authCookie.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Add(authCookie);

            HttpCookie roleCooke = new HttpCookie("role");
            roleCooke.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Add(roleCooke);

            return Redirect("/Home/Index");
        }

    }
}