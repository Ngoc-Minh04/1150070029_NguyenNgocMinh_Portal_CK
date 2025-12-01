using System;
using System.Collections.Generic;

namespace BaiCuaMinh.Models.Entities
{
    public class GioHang
    {
        public int Id { get; set; }
        public int TaiKhoanId { get; set; }
        public DateTime NgayCapNhat { get; set; }

        // Liên kết
        public TaiKhoan TaiKhoan { get; set; }
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}
