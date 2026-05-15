using System;
using System.Collections.Generic;
using System.Data;
using DAO;
using DTO;

namespace BUS
{
    public class DonBUS
    {
        DonDAO dao = new DonDAO();

        // -------------------------------------------------------
        // HÀM CŨ: Lấy toàn bộ đơn hàng
        // -------------------------------------------------------
        public List<DonDTO> LayDon()
        {
            return dao.GetDon();
        }

        // -------------------------------------------------------
        // HÀM CŨ: Lấy chi tiết món theo mã đơn (DataTable)
        // -------------------------------------------------------
        public DataTable LayChiTietTheoMaDon(int maDon)
        {
            return dao.LayChiTietTheoMaDon(maDon);
        }

        // -------------------------------------------------------
        // HÀM CŨ: Đếm đơn mới (cho badge chuông)
        // -------------------------------------------------------
        public int DemDonHangMoi()
        {
            return dao.DemDonHangMoi();
        }

        // -------------------------------------------------------
        // HÀM CŨ: Xác nhận đơn → 'Đang phục vụ'
        // -------------------------------------------------------
        public bool XacNhanDonHang(int maDon)
        {
            return dao.XacNhanDonHang(maDon);
        }

        // -------------------------------------------------------
        // HÀM CŨ: Thêm đơn mới
        // -------------------------------------------------------
        public void ThemDon(DonDTO don)
        {
            dao.ThemDon(don);
        }

        // -------------------------------------------------------
        // HÀM MỚI: Lấy đơn theo trạng thái (cho popup xác nhận)
        // -------------------------------------------------------
        public List<DonDTO> LayDonTheoTrangThai(string trangThai)
        {
            return dao.GetDonTheoTrangThai(trangThai);
        }

        // -------------------------------------------------------
        // HÀM MỚI: Hủy đơn
        // -------------------------------------------------------
        public bool HuyDon(int maDon)
        {
            return dao.HuyDon(maDon);
        }
    }
}