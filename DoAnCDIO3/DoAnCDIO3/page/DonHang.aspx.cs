using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class DonHang : System.Web.UI.Page
    {
        string stcn = @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDuLieuMua();
            }
        }
       

        private void LoadDuLieuMua()
        {
            DataTable dt = Session["GioHangMua"] as DataTable;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvXacNhan.DataSource = dt;
                gvXacNhan.DataBind();

                decimal tongTien = 0;
                foreach (DataRow row in dt.Rows)
                {
                    decimal gia = Convert.ToDecimal(row["Gia"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    tongTien += gia * soLuong;
                }
                lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + "VNĐ";
            }
            else
            {
                Response.Redirect("~/page/GioHang.aspx");
            }
        }

        protected void btnXacNhan_Click(object sender, EventArgs e)
        {
            DataTable dt = Session["GioHangMua"] as DataTable;
            if (dt == null || dt.Rows.Count == 0) return;

            string maND = Session["MaND"].ToString();

            using (SqlConnection conn = new SqlConnection(stcn))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Thêm đơn hàng
                    string insertDonHang = "INSERT INTO DonHang (MaND, NgayDat) OUTPUT INSERTED.MaDH VALUES (@MaND, GETDATE())";
                    SqlCommand cmdDonHang = new SqlCommand(insertDonHang, conn, tran);
                    cmdDonHang.Parameters.AddWithValue("@MaND", maND);
                    int maDonHang = (int)cmdDonHang.ExecuteScalar();

                    foreach (DataRow row in dt.Rows)
                    {
                        string maSP = row["MaSP"].ToString();
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal donGia = Convert.ToDecimal(row["Gia"]);

                        // Thêm vào ChiTietDonHang
                        string insertCTDH = @"INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, DonGia)
                                      VALUES (@MaDH, @MaSP, @SL, @DG)";
                        SqlCommand cmdCTDH = new SqlCommand(insertCTDH, conn, tran);
                        cmdCTDH.Parameters.AddWithValue("@MaDH", maDonHang);
                        cmdCTDH.Parameters.AddWithValue("@MaSP", maSP);
                        cmdCTDH.Parameters.AddWithValue("@SL", soLuong);
                        cmdCTDH.Parameters.AddWithValue("@DG", donGia);
                        cmdCTDH.ExecuteNonQuery();

                        // Xóa khỏi ChiTietGioHang
                        string deleteCTGH = @"DELETE FROM ChiTietGioHang
                                      WHERE MaSP = @MaSP AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                        SqlCommand cmdXoa = new SqlCommand(deleteCTGH, conn, tran);
                        cmdXoa.Parameters.AddWithValue("@MaSP", maSP);
                        cmdXoa.Parameters.AddWithValue("@MaND", maND);
                        cmdXoa.ExecuteNonQuery();
                    }

                    tran.Commit();
                    Session["GioHangMua"] = null;
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Mua hàng thành công!'); window.location='GioHang.aspx';", true);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Lỗi: " + ex.Message.Replace("'", "\\'") + "');", true);
                }

            }
        }

    }
}