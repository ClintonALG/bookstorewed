using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class THELOAI
    {
        [Key]
        [StringLength(10)]
        public string MaTL { get; set; }

        [StringLength(50)]
        public string TenTL { get; set; }
        public virtual ICollection<SACH> Saches { get; set; }

    }

}