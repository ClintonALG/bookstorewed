using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class TK_KHACHHANG
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(30)]
        [ForeignKey("TAIKHOAN")]
        public string UserName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        [ForeignKey("KHACHHANG")]
        public string MaKhach { get; set; }

        public virtual TAIKHOAN TAIKHOAN { get; set; }

        public virtual KHACHHANG KHACHHANG { get; set; }
    }

}