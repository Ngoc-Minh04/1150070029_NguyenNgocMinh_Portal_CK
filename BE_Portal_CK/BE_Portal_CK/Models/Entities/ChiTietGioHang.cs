namespace BaiCuaMinh.Models.Entities
{
    public class ChiTietGioHang
    {
        public int Id { get; set; }
        public int GioHangId { get; set; }
        public int SanPhamId { get; set; }
        public int SoLuong { get; set; }

        // Quan hệ khóa ngoại
        public GioHang GioHang { get; set; }
        public SanPham SanPham { get; set; }
    }
}
