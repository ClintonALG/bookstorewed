using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class CT_PHIEUNHAP
    {
        [Key]
        [StringLength(10)]
        public string MaCTPN { get; set; }

        [ForeignKey("PHIEUNHAP")]
        public string MaPN { get; set; }

        [StringLength(10)]
        public string MaSach { get; set; }

        [StringLength(50)]
        public string TenSach { get; set; }

        [StringLength(10)]
        public string MaTacGia { get; set; }

        [StringLength(50)]
        public string TenTG { get; set; }

        [StringLength(10)]
        public string MaNXB { get; set; }

        [StringLength(50)]
        public string TenNXB { get; set; }

        public int NamXB { get; set; }

        [StringLength(10)]
        public string MaTheLoai { get; set; }

        [StringLength(20)]
        public string TenTL { get; set; }

        public int SoLuong { get; set; } = 0;

        [Column(TypeName = "money")]
        public decimal GiaBan { get; set; } = 0;

        [StringLength(100)]
        public string MoTa { get; set; } = "CHƯA CÓ MÔ TẢ";
        public virtual PHIEUNHAP PHIEUNHAP { get; set; }
    }

}