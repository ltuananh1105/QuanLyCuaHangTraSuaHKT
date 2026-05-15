using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using DTO;
using System.Collections.Generic;

namespace TraSua_API.Controllers
{
    [Route("api/donhang")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        // ✅ Khớp với DonDAO.cs của WinForm (chữ hoa L: QuanLy)
        string connStr = @"Data Source=TUANANH;Initial Catalog=QuanLyCuaHangTraSua_HKT;Integrated Security=True";

        // GET: api/donhang
        [HttpGet]
        public IActionResult Get()
        {
            var list = new List<DonDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "SELECT * FROM DonHang ORDER BY MaDon DESC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var don = new DonDTO
                        {
                            MaDon = (int)reader["MaDon"],
                            ThoiGian = (System.DateTime)reader["ThoiGian"],
                            TrangThai = reader["TrangThai"].ToString(),
                            MaBan = reader["MaBan"] == System.DBNull.Value ? (int?)null : (int)reader["MaBan"]
                        };
                        list.Add(don);
                    }
                    reader.Close();

                    foreach (var don in list)
                    {
                        string sqlChiTiet = "SELECT TenSP, SoLuong FROM ChiTietDon WHERE MaDon=@MaDon";
                        SqlCommand cmdChi = new SqlCommand(sqlChiTiet, conn);
                        cmdChi.Parameters.AddWithValue("@MaDon", don.MaDon);
                        var readerChi = cmdChi.ExecuteReader();
                        while (readerChi.Read())
                        {
                            don.ChiTiet.Add(new ChiTietDonDTO
                            {
                                TenSP = readerChi["TenSP"].ToString(),
                                SoLuong = (int)readerChi["SoLuong"]
                            });
                        }
                        readerChi.Close();
                    }
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest("Lỗi kết nối SQL: " + ex.Message);
            }

            return Ok(list);
        }

        // POST: api/donhang
        [HttpPost]
        public IActionResult Post([FromBody] DonDTO don)
        {
            if (don == null || don.ChiTiet == null || don.ChiTiet.Count == 0)
                return BadRequest("Dữ liệu đơn hàng không hợp lệ.");

            if (don.MaBan == null || don.MaBan <= 0)
                return BadRequest("Thiếu thông tin bàn (maBan). Vui lòng nhập số bàn.");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string sqlInsertDon =
                        "INSERT INTO DonHang(ThoiGian, TrangThai, MaBan) " +
                        "OUTPUT INSERTED.MaDon " +
                        "VALUES(@ThoiGian, @TrangThai, @MaBan)";

                    SqlCommand cmd = new SqlCommand(sqlInsertDon, conn, transaction);
                    cmd.Parameters.AddWithValue("@ThoiGian", System.DateTime.Now);
                    cmd.Parameters.AddWithValue("@TrangThai", don.TrangThai ?? "Mới");
                    cmd.Parameters.AddWithValue("@MaBan", (object)don.MaBan ?? System.DBNull.Value);

                    int newId = (int)cmd.ExecuteScalar();

                    if (newId > 0)
                    {
                        foreach (var ct in don.ChiTiet)
                        {
                            string sqlInsertCT =
                                "INSERT INTO ChiTietDon(MaDon, MaMon, TenSP, SoLuong, Gia) " +
                                "VALUES(@MaDon, @MaMon, @TenSP, @SoLuong, @Gia)";
                            SqlCommand cmdCT = new SqlCommand(sqlInsertCT, conn, transaction);
                            cmdCT.Parameters.AddWithValue("@MaDon", newId);
                            cmdCT.Parameters.AddWithValue("@MaMon", ct.MaMon > 0 ? ct.MaMon : 1);
                            cmdCT.Parameters.AddWithValue("@TenSP", ct.TenSP);
                            cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmdCT.Parameters.AddWithValue("@Gia", ct.Gia);
                            cmdCT.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return Ok(new { message = "Thành công!", maDon = newId });
                }
                catch (System.Exception ex)
                {
                    transaction.Rollback();
                    return BadRequest("LỖI: " + ex.Message);
                }
            }
        }
    }
}