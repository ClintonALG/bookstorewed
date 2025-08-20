using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class KHACHHANG
    {
        [Key]
        [StringLength(10)]
        public string MaKhach { get; set; }

        [StringLength(50)]
        public string HoVaTen { get; set; }

        [StringLength(50)]
        public string DChi { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(11)]
        public string SDT { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(100)]
        public string Email { get; set; } = "KHÔNG XÁC ĐỊNH";
        public virtual ICollection<HOADON> HoaDons { get; set; }
        public virtual ICollection<TK_KHACHHANG> TaiKhoanKhachHangs { get; set; }
    }

}