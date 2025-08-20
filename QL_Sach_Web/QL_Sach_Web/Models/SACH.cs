using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class SACH
    {
        [Key]
        [StringLength(10)]
        public string MaSach { get; set; }

        [StringLength(50)]
        public string TenSach { get; set; }

        [ForeignKey("TACGIA")]
        public string MaTacGia { get; set; }

        [ForeignKey("NXB")]
        public string MaNXB { get; set; }

        public int NamXB { get; set; }

        [ForeignKey("THELOAI")]
        public string MaTheLoai { get; set; }

        public int SoLuong { get; set; } = 0;

        public double GiaBan { get; set; } = 0;
        public string image { get; set; }

        [StringLength(100)]
        public string MoTa { get; set; } = "CHƯA CÓ MÔ TẢ";
        public virtual TACGIA TACGIA { get; set; }
        public virtual NXB NXB { get; set; }
        public virtual THELOAI THELOAI { get; set; }
    }

}