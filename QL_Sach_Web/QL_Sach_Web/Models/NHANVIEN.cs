using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class NHANVIEN
    {
        [Key]
        [StringLength(10)]
        public string MaNV { get; set; }

        [StringLength(50)]
        public string HoVaTen { get; set; }

        [StringLength(3)]
        public string GTinh { get; set; }

        [StringLength(30)]
        public string ChucVu { get; set; } = "BÁN HÀNG";

        [Column(TypeName = "money")]
        public decimal Luong { get; set; } = 0;

        [StringLength(50)]
        public string DChi { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(11)]
        public string SDT { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(100)]
        public string Email { get; set; } = "KHÔNG XÁC ĐỊNH";

        public virtual ICollection<HOADON> HoaDons { get; set; }
        public virtual ICollection<TK_NHANVIEN> TK_NhanViens { get; set; }
    }
}