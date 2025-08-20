using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class TACGIA
    {
        [Key]
        [StringLength(10)]
        public string MaTG { get; set; }

        [StringLength(50)]
        public string TenTG { get; set; }

        [StringLength(20)]
        public string QuocTich { get; set; } = "KHÔNG XÁC ĐỊNH";

        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }
        public virtual ICollection<SACH> Saches { get; set; }

    }

}