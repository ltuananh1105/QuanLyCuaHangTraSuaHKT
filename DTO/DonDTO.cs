// DonDTO.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace DTO
{
    public class DonDTO
    {
        public int MaDon { get; set; }
        public DateTime ThoiGian { get; set; }
        public string TrangThai { get; set; }
        public int? MaBan { get; set; }
        public string TenBan { get; set; }
        public List<ChiTietDonDTO> ChiTiet { get; set; } = new List<ChiTietDonDTO>();

        // Tổng tiền tính từ chi tiết
        public decimal TongTien => ChiTiet != null
            ? ChiTiet.Sum(x => x.Gia * x.SoLuong)
            : 0;

        // Hiển thị "X phút trước"
        public string ThoiGianHienThi
        {
            get
            {
                var diff = DateTime.Now - ThoiGian;
                if (diff.TotalMinutes < 1) return "Vừa xong";
                if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} phút trước";
                return $"{(int)diff.TotalHours} giờ trước";
            }
        }
    }
}