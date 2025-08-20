using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class HOADON
    {
        [Key]
        [StringLength(10)]
        public string MaHD { get; set; }

        [ForeignKey("KHACHHANG")]
        public string MaKhach { get; set; }

        [ForeignKey("NHANVIEN")]
        public string MaNV { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayLap { get; set; }

        [Column(TypeName = "money")]
        public decimal TongTien { get; set; }
        public virtual KHACHHANG KHACHHANG { get; set; }
        public virtual NHANVIEN NHANVIEN { get; set; }
        public virtual ICollection<CT_HOADON> CT_HoaDons { get; set; }
    }

}