using QL_Sach_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QL_Sach_Web.Controllers
{
    public class NhanVienController : Controller
    {
        // GET: Customer
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Detail(string maNV)
        {
            MyDBContext dbt = new MyDBContext();
            NHANVIEN nv = dbt.NHANVIEN.Where(u => u.MaNV == maNV.Trim()).FirstOrDefault();
            return View(nv);
        }
        public ActionResult ADD(string username)
        {
            HttpCookie user = new HttpCookie("user", username);
            Response.Cookies.Add(user);
            MyDBContext db = new MyDBContext();

            // Lấy mã khách hàng cuối cùng (giả sử mã khách hàng là số tự động và tăng dần)
            var lastCustomer = db.NHANVIEN.OrderByDescending(k => k.MaNV).FirstOrDefault();
            string nextMaNV;

            // Lấy số từ mã khách hàng cuối cùng và tăng lên 1
            int lastNumber = Int32.Parse(lastCustomer.MaNV.Substring(2));
            nextMaNV = "NV" + (lastNumber + 1).ToString("D3"); // Đảm bảo là 3 chữ số

            var newCustomer = new NHANVIEN
            {
                MaNV = nextMaNV
            };
            return View(newCustomer);
        }
        [HttpPost]
        public ActionResult ADD(NHANVIEN kh)
        {
            MyDBContext db = new MyDBContext();
            db.NHANVIEN.Add(kh);
            db.SaveChanges();

            // Tạo tài khoản mới cho khách hàng
            TK_NHANVIEN tk = new TK_NHANVIEN();
            tk.UserName = Request.Cookies["auth"].Value;

            var lastNV = db.NHANVIEN
                              .OrderByDescending(k => k.MaNV) // Sắp xếp giảm dần
                              .FirstOrDefault(); // Lấy bản ghi đầu tiên sau khi sắp xếp

            if (lastNV != null)
            {
                tk.MaNV = lastNV.MaNV;
            }

            db.TK_NHANVIEN.Add(tk);
            db.SaveChanges();

            // Chuyển hướng đến trang đăng nhập
            return Redirect("/Home/Index");
        }
        public ActionResult Update(string MaNV)
        {
            MyDBContext db = new MyDBContext();
            NHANVIEN kh = db.NHANVIEN.Where(u => u.MaNV == MaNV.Trim()).FirstOrDefault();
            return View(kh);
        }
        [HttpPost]
        public ActionResult Update(NHANVIEN nhanvien)
        {
            MyDBContext db = new MyDBContext();
            NHANVIEN nv = db.NHANVIEN.Where(k => k.MaNV == nhanvien.MaNV.Trim()).FirstOrDefault();

            if (nv != null)
            {
                nv.HoVaTen = nhanvien.HoVaTen;
                nv.DChi = nhanvien.DChi;
                nv.SDT = nhanvien.SDT;
                nv.Luong = nhanvien.Luong;
                nv.Email = nhanvien.Email;
                nv.ChucVu = nhanvien.ChucVu;

                db.SaveChanges();
            }
            return RedirectToAction("DanhSach_NV");
        }
        public ActionResult Delete(string MaNV)
        {
            MyDBContext dbt = new MyDBContext();
            NHANVIEN nv = dbt.NHANVIEN.Where(u => u.MaNV == MaNV.Trim()).FirstOrDefault();
            return View(nv);
        }
        [HttpPost]
        public ActionResult Delete(NHANVIEN nhanvien)
        {
            MyDBContext db = new MyDBContext();
            var tknv = db.TK_NHANVIEN
                .Where(k => k.NHANVIEN.MaNV == nhanvien.MaNV.Trim())
                .FirstOrDefault();
            if (tknv != null)
            {
                db.TK_NHANVIEN.Remove(tknv);
            }
            var tk = db.TAIKHOAN
                .Where(n => n.UserName == nhanvien.Email)
                .FirstOrDefault();
            if (tk != null)
            {
                db.TAIKHOAN.Remove(tk);
            }
            var nv = db.NHANVIEN
                .Where(k => k.MaNV == nhanvien.MaNV.Trim())
                .FirstOrDefault();
            if (nv != null)
            {
                db.NHANVIEN.Remove(nv);
            }
            db.SaveChanges();

            return Redirect("DanhSach_NV");
        }
        public ActionResult Detail_KH(string Makhach)
        {
            MyDBContext ctx = new MyDBContext();
            KHACHHANG kh = ctx.KHACHHANG.Where(t=>t.MaKhach == Makhach).FirstOrDefault();
            return View(kh);
        }
        public ActionResult Delete_KH(string Makhach)
        {
            MyDBContext dbt = new MyDBContext();
            KHACHHANG kh = dbt.KHACHHANG.Where(u => u.MaKhach == Makhach.Trim()).FirstOrDefault();
            return View(kh);
        }
        [HttpPost]
        public ActionResult Delete_KH(KHACHHANG kh)
        {
            MyDBContext db = new MyDBContext();
            var tkkh = db.TK_KHACHHANG
                .Where(k => k.KHACHHANG.MaKhach == kh.MaKhach.Trim())
                .FirstOrDefault();
            if (tkkh != null)
            {
                db.TK_KHACHHANG.Remove(tkkh);
            }
            var tk = db.TAIKHOAN
                .Where(n => n.UserName == kh.Email)
                .FirstOrDefault();
            if (tk != null)
            {
                db.TAIKHOAN.Remove(tk);
            }
            var khach = db.KHACHHANG
                .Where(k => k.MaKhach == kh.MaKhach.Trim())
                .FirstOrDefault();
            if (khach != null)
            {
                db.KHACHHANG.Remove(khach);
            }
            db.SaveChanges();

            return Redirect("DanhSach_KH");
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
            myUser.RoleD = "NHÂN VIÊN";
            db.TAIKHOAN.Add(myUser);
            db.SaveChanges();

            return RedirectToAction("DanhSach_NV");
        }
         
        public ActionResult DS_HoaDon()
        {
            MyDBContext db = new MyDBContext();
            List<HOADON> lspn = db.HOADON.ToList();
            return View(lspn);
        }
        public ActionResult DS_CT_HoaDon(string MaHD)
        {
            MyDBContext db = new MyDBContext();
            List<CT_HOADON> lscthd = db.CT_HOADON.Where(t => t.MaHD == MaHD).ToList();
            return View(lscthd);
        }
         
        public ActionResult DS_PhieuNhap()
        {
            MyDBContext db = new MyDBContext();
            List<PHIEUNHAP> lspn = db.PHIEUNHAP.ToList();
            return View(lspn);
        }
        public ActionResult DS_CT_PhieuNhap(string MaPN)
        {
            MyDBContext db = new MyDBContext();
            List<CT_PHIEUNHAP> lsctpn = db.CT_PHIEUNHAP.Where(t=>t.MaPN == MaPN).ToList();
            ViewBag.id= MaPN;
            return View(lsctpn);
        }
        public ActionResult Detail_SACH(string masach)
        {
            MyDBContext db = new MyDBContext();
            SACH sACH = db.SACH.Where(t=>t.MaSach == masach).FirstOrDefault();
            return View(sACH);
        }
        public ActionResult ADD_sach()
        {
            MyDBContext db = new MyDBContext();

            ViewBag.ds_tg = db.TACGIA.ToList();
            ViewBag.ds_nxb = db.NXB.ToList();
            ViewBag.ds_tl = db.THELOAI.ToList();

            var lastSACH = db.SACH.OrderByDescending(k => k.MaSach).FirstOrDefault();
            string nextSACH;

            // Lấy số từ mã khách hàng cuối cùng và tăng lên 1
            int lastNumber = Int32.Parse(lastSACH.MaSach.Substring(2));
            nextSACH = "S" + (lastNumber + 1).ToString("D3"); // Đảm bảo là 3 chữ số

            var newSACH = new SACH
            {
                MaSach = nextSACH
            };
            return View(newSACH);
        }
        [HttpPost]
        public ActionResult ADD_sach(SACH sACH)
        {
            MyDBContext db = new MyDBContext();
            db.SACH.Add(sACH);
            db.SaveChanges();
            return Redirect("DanhSach_SanPham");
        }
        public ActionResult Update_sach(string masach)
        {
            MyDBContext db = new MyDBContext();
            SACH sACH = db.SACH.Where(t => t.MaSach == masach.Trim()).FirstOrDefault();
            return View(sACH);
        }
        [HttpPost]
        public ActionResult Update_sach(SACH sACH)
        {
            MyDBContext db = new MyDBContext();
            SACH nv = db.SACH.Where(k => k.MaSach == sACH.MaSach.Trim()).FirstOrDefault();

            if (nv != null)
            {
                nv.SoLuong = sACH.SoLuong;
                nv.GiaBan = sACH.GiaBan;

                db.SaveChanges();
            }
            return RedirectToAction("DanhSach_SanPham");
        }
        public ActionResult DELETE_sach(string masach)
        {
            MyDBContext db = new MyDBContext();
            SACH sACH = db.SACH.Where(t=>t.MaSach == masach).FirstOrDefault();
            return View(sACH);
        }
        [HttpPost]
        public ActionResult DELETE_sach(SACH sACH)
        {
            MyDBContext db = new MyDBContext();
            SACH s = db.SACH.Where(t=>t.MaSach == sACH.MaSach).FirstOrDefault();
            db.SACH.Remove(s);
            db.SaveChanges();
            return Redirect("DanhSach_SanPham");
        }
         
        public ActionResult DanhSach_NV()
        {
            MyDBContext db = new MyDBContext();
            List<TK_NHANVIEN> ls_nv = db.TK_NHANVIEN.ToList(); 
            return View(ls_nv);
        }
         
        public ActionResult DanhSach_KH()
        {
            MyDBContext db = new MyDBContext();
            List<TK_KHACHHANG> ls_KH = db.TK_KHACHHANG.ToList();
            return View(ls_KH);
        }
        public ActionResult DanhSach_SanPham()
        {
            MyDBContext dB = new MyDBContext();
            List<SACH> lss = dB.SACH.ToList();
            return View(lss);
        }


    }
}