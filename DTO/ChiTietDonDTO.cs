using System;


namespace DTO
{
    public class ChiTietDonDTO
    {
        public int MaMon { get; set; }        // ID sản phẩm
        public string TenSP { get; set; }     // Tên sản phẩm
        public int SoLuong { get; set; }      // Số lượng
        public decimal Gia { get; set; }
    }
}