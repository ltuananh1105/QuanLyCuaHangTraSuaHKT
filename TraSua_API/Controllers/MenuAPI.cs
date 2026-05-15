using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace TraSua_API.Controllers
{
    [Route("api/menu")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetMenu()
        {
            // Connection string: thay TUANANH bằng tên máy / instance SQL của bạn
            string connStr = @"Data Source=TUANANH;Initial Catalog=QuanlyCuaHangTraSua_HKT;Integrated Security=True";
            var list = new List<object>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {   
                    conn.Open();
                    string sql = "SELECT TenSP, DonGiaL FROM SanPham WHERE TrangThai=1";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            tensanpham = reader["TenSP"].ToString(),
                            dongia = Convert.ToInt32(reader["DonGiaL"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi kết nối SQL: " + ex.Message);
            }

            return Ok(list);
        }
    
    }
}