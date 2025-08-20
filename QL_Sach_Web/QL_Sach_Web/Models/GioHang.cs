using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class GioHang
    {
        [Key, Column(Order = 0)]
        [StringLength(10)]
        public string MaGH { get; set; }

        [Key, Column(Order = 1)]
        [ForeignKey("SACH")]
        [StringLength(10)]
        public string MaSach { get; set; }

        public double DonGia { get; set; }
        public int SoLuong { get; set; }

        public double ThanhTien => SoLuong * DonGia;
        public virtual SACH SACH { get; set; }
        public virtual ICollection<SACH> Saches { get; set; }
    }

}