using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class PHIEUNHAP
    {
        [Key]
        [StringLength(10)]
        public string MaPN { get; set; }

        [ForeignKey("NHACUNGCAP")]
        public string MaNCC { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayLap { get; set; }

        [Column(TypeName = "money")]
        public decimal TongTien { get; set; }
        public virtual NHACUNGCAP NHACUNGCAP { get; set; }
        public virtual ICollection<CT_PHIEUNHAP> Ct_PhieuNhaps { get; set; }
    }

}