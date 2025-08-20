using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class TAIKHOAN
    {
        [Key]
        [StringLength(30)]
        public string UserName { get; set; }

        [Required]
        [StringLength(60)]
        public string PassWord { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^(NHÂN VIÊN|ADMIN|KHÁCH HÀNG)$", ErrorMessage = "Role must be either 'NHÂN VIÊN', 'ADMIN', or 'KHÁCH HÀNG'")]
        public string RoleD { get; set; }

        public virtual ICollection<TK_KHACHHANG> TK_KhachHangs { get; set; }
        public virtual ICollection<TK_NHANVIEN> TK_NhanViens { get; set; }
    }


}