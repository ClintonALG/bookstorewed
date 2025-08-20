using QL_Sach_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Services;

namespace QL_Sach_Web.Controllers
{
    public class GioHangController : Controller
    {
        // Trang chính của giỏ hàng
        public ActionResult Index()
        {
            MyDBContext db = new MyDBContext();
            return View(db.GIOHANG.ToList());
        }

        public ActionResult ThanhToan()
        {
            using (var db = new MyDBContext())
            {
                // Tính tổng tiền từ giỏ hàng
                var tongtien = db.GIOHANG.ToList().Sum(t => t.ThanhTien);

                // Lấy mã hóa đơn tiếp theo
                var lastHD = db.HOADON.OrderByDescending(k => k.MaHD).FirstOrDefault();
                string nextMaHD = "HD001";
                if (lastHD != null)
                {
                    int lastNumber = Int32.Parse(lastHD.MaHD.Substring(2));
                    nextMaHD = "HD" + (lastNumber + 1).ToString("D3");
                }

                // Tạo hóa đơn mới
                Random random = new Random();
                var maKhach = Request.Cookies["MaKH"]?.Value; // Kiểm tra nếu không có cookie
                if (string.IsNullOrEmpty(maKhach))
                {
                    // Xử lý khi không tìm thấy mã khách hàng (tùy logic của bạn)
                    return RedirectToAction("ErrorPage", "Home");
                }

                HOADON hd = new HOADON
                {
                    MaHD = nextMaHD,
                    MaKhach = maKhach,
                    MaNV = $"NV00{random.Next(1, 10):D1}", // Random từ NV001 đến NV009
                    NgayLap = DateTime.Now,
                    TongTien = (decimal)tongtien,
                };
                db.HOADON.Add(hd);
                db.SaveChanges(); // Lưu hóa đơn trước

                // Lấy mã chi tiết hóa đơn tiếp theo
                var lastCTHD = db.CT_HOADON.OrderByDescending(k => k.MaCTHD).FirstOrDefault();
                int lastNumberCT = lastCTHD == null ? 0 : Int32.Parse(lastCTHD.MaCTHD.Substring(4));

                // Thêm các chi tiết hóa đơn
                foreach (var gh in db.GIOHANG.ToList())
                {
                    string nextMaCTHD = "CTHD" + (++lastNumberCT).ToString("D3");

                    CT_HOADON cthd = new CT_HOADON
                    {
                        MaHD = nextMaHD,
                        MaCTHD = nextMaCTHD,
                        MaSach = gh.MaSach.ToString(),
                        DonGia = (decimal)gh.DonGia,
                        SoLuong = gh.SoLuong,
                    };

                    db.CT_HOADON.Add(cthd);
                }

                db.SaveChanges(); // Lưu chi tiết hóa đơn

                // Xóa giỏ hàng sau khi thanh toán
                db.GIOHANG.RemoveRange(db.GIOHANG);
                db.SaveChanges();

                // Điều hướng sau khi thanh toán thành công
                return RedirectToAction("Index", "Home");
            }
        }



        // Thêm sản phẩm vào giỏ hàng
        public ActionResult ThemVaoGio(string id)
        {
            MyDBContext db = new MyDBContext();
            string username = Request.Cookies["auth"].Value;
            TK_KHACHHANG makh = db.TK_KHACHHANG.Where(t=>t.UserName == username).FirstOrDefault();
            HttpCookie mkCookie = new HttpCookie("MaKH", makh.MaKhach);
            Response.Cookies.Add(mkCookie);
            GioHang gh = db.GIOHANG.Where(a=>a.MaSach == id).FirstOrDefault();
            if(gh != null)
            {
                gh.SoLuong += 1;
            }
            else
            {
                SACH s = db.SACH.Where(t => t.MaSach == id).FirstOrDefault();
                GioHang newgh = new GioHang
                {
                    MaGH = makh.MaKhach,
                    MaSach = id,
                    DonGia = ((int)s.GiaBan),
                    SoLuong = 1,
                };
                db.GIOHANG.Add(newgh);
            }
            db.SaveChanges();
           
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public ActionResult XoaKhoiGio(string masach)
        {
            MyDBContext mydb = new MyDBContext();
            GioHang gh = mydb.GIOHANG.Where(t=>t.MaSach == masach).FirstOrDefault();
            mydb.GIOHANG.Remove(gh);
            mydb.SaveChanges(); 

            return RedirectToAction("Index");
        }

    }
}