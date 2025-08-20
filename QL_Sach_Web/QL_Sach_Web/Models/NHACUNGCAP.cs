using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class NHACUNGCAP
    {
        [Key]
        [StringLength(10)]
        public string MaNCC { get; set; }

        [StringLength(50)]
        public string TenNCC { get; set; }

        [StringLength(100)]
        public string DChi { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(11)]
        public string SDT { get; set; } = "KHÔNG XÁC ĐỊNH";
        public virtual ICollection<PHIEUNHAP> PhieuNhaps { get; set; }

    }

}