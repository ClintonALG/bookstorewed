using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class CT_HOADON
    {
        [Key]
        [StringLength(10)]
        public string MaCTHD { get; set; }

        [ForeignKey("HOADON")]
        public string MaHD { get; set; }

        [ForeignKey("SACH")]
        public string MaSach { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "money")]
        public decimal DonGia { get; set; }
        public virtual HOADON HOADON { get; set; }
        public virtual SACH SACH { get; set; }
    }

}