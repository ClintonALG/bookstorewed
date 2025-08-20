using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class NXB
    {
        [Key]
        [StringLength(10)]
        public string MaNXB { get; set; }

        [StringLength(50)]
        public string TenNXB { get; set; }

        [StringLength(50)]
        public string DChi { get; set; } = "KHÔNG XÁC ĐỊNH";

        [StringLength(11)]
        public string SDT { get; set; } = "KHÔNG XÁC ĐỊNH";
        public virtual ICollection<SACH> Saches { get; set; }

    }

}