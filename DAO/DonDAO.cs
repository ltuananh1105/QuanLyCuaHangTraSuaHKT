using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class DonDAO
    {
        // Dùng chung connection string với cả project
        string connStr = @"Server=TUANANH;Database=QuanLyCuaHangTraSua_HKT;Trusted_Connection=True;";

        // -------------------------------------------------------
        // HÀM CŨ: Đếm đơn mới (dùng cho badge chuông)
        // -------------------------------------------------------
        public int DemDonHangMoi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM DonHang WHERE TrangThai = N'Mới'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch { return 0; }
        }

        // -------------------------------------------------------
        // HÀM CŨ: Lấy tất cả đơn
        // -------------------------------------------------------
        public List<DonDTO> GetDon()
        {
            List<DonDTO> ds = new List<DonDTO>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM DonHang ORDER BY MaDon DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(new DonDTO
                    {
                        MaDon = (int)reader["MaDon"],
                        ThoiGian = (DateTime)reader["ThoiGian"],
                        TrangThai = reader["TrangThai"].ToString()
                    });
                }
            }
            return ds;
        }

        // -------------------------------------------------------
        // HÀM CŨ: Xác nhận đơn → chuyển sang 'Đang phục vụ'
        // -------------------------------------------------------
        public bool XacNhanDonHang(int maDon)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE DonHang SET TrangThai = N'Đang phục vụ' WHERE MaDon = @md";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@md", maDon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }

        // -------------------------------------------------------
        // HÀM CŨ: Thêm đơn (từ API khi khách quét QR)
        // -------------------------------------------------------
        public void ThemDon(DonDTO don)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string queryDon = "INSERT INTO DonHang(ThoiGian, TrangThai) OUTPUT INSERTED.MaDon VALUES(@tg, @tt)";
                SqlCommand cmd = new SqlCommand(queryDon, conn);
                cmd.Parameters.AddWithValue("@tg", DateTime.Now);
                cmd.Parameters.AddWithValue("@tt", "Mới");
                int maDon = (int)cmd.ExecuteScalar();

                foreach (var ct in don.ChiTiet)
                {
                    string queryCT = "INSERT INTO ChiTietDon(MaDon, MaMon, SoLuong, Gia) VALUES(@md, @mm, @sl, @gia)";
                    SqlCommand cmdCT = new SqlCommand(queryCT, conn);
                    cmdCT.Parameters.AddWithValue("@md", maDon);
                    cmdCT.Parameters.AddWithValue("@mm", ct.MaMon);
                    cmdCT.Parameters.AddWithValue("@sl", ct.SoLuong);
                    cmdCT.Parameters.AddWithValue("@gia", ct.Gia);
                    cmdCT.ExecuteNonQuery();
                }
            }
        }

        // -------------------------------------------------------
        // HÀM CŨ: Lấy chi tiết theo mã đơn (dùng DataTable)
        // -------------------------------------------------------
        public DataTable LayChiTietTheoMaDon(int maDon)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // ChiTietDon đã có sẵn cột TenSP, không cần JOIN
                string sql = @"SELECT TenSP, SoLuong, Gia 
                               FROM ChiTietDon 
                               WHERE MaDon = @md";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@md", maDon);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // -------------------------------------------------------
        // HÀM MỚI: Lấy danh sách đơn theo trạng thái + tên bàn
        // (dùng cho form popup xác nhận đơn)
        // -------------------------------------------------------
        public List<DonDTO> GetDonTheoTrangThai(string trangThai)
        {
            List<DonDTO> ds = new List<DonDTO>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"
                    SELECT dh.MaDon, dh.ThoiGian, dh.TrangThai, dh.MaBan, b.TenBan
                    FROM DonHang dh
                    LEFT JOIN Ban b ON dh.MaBan = b.MaBan
                    WHERE dh.TrangThai = @tt
                    ORDER BY dh.ThoiGian DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tt", trangThai);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(new DonDTO
                    {
                        MaDon = (int)reader["MaDon"],
                        ThoiGian = (DateTime)reader["ThoiGian"],
                        TrangThai = reader["TrangThai"].ToString(),
                        MaBan = reader["MaBan"] == DBNull.Value ? (int?)null : (int)reader["MaBan"],
                        TenBan = reader["TenBan"] == DBNull.Value ? "Không rõ bàn" : reader["TenBan"].ToString()
                    });
                }
            }

            // Load chi tiết món cho từng đơn
            foreach (var don in ds)
                don.ChiTiet = GetChiTietDonDTO(don.MaDon);

            return ds;
        }

        // -------------------------------------------------------
        // HÀM MỚI: Lấy chi tiết đơn dạng List<ChiTietDonDTO>
        // (dùng cho form popup - TenSP lấy thẳng từ ChiTietDon)
        // -------------------------------------------------------
        public List<ChiTietDonDTO> GetChiTietDonDTO(int maDon)
        {
            List<ChiTietDonDTO> ds = new List<ChiTietDonDTO>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // ChiTietDon đã lưu sẵn TenSP khi khách đặt qua QR
                string sql = "SELECT MaMon, TenSP, SoLuong, Gia FROM ChiTietDon WHERE MaDon = @md";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@md", maDon);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(new ChiTietDonDTO
                    {
                        MaMon = (int)reader["MaMon"],
                        TenSP = reader["TenSP"].ToString(),
                        SoLuong = (int)reader["SoLuong"],
                        Gia = (decimal)reader["Gia"]
                    });
                }
            }
            return ds;
        }

        // -------------------------------------------------------
        // HÀM MỚI: Hủy đơn → chuyển sang 'Hủy'
        // -------------------------------------------------------
        public bool HuyDon(int maDon)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE DonHang SET TrangThai = N'Hủy' WHERE MaDon = @md";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@md", maDon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
        }
    }
}