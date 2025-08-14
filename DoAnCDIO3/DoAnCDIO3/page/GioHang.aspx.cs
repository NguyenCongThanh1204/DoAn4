using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.page
{
    public partial class GioHang : System.Web.UI.Page
    {
        string stcn = @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["MaND"] != null)
                {
                    LoadGioHang();
                }
                else
                {
                    Response.Redirect("~/page/DangNhap.aspx");
                }
            }
        }

        private void LoadGioHang()
        {
            string query = @"
        SELECT cth.MaSP, sp.TenSP, sp.HinhAnh, sp.MauSac, sp.Size, sp.Gia, cth.SoLuong,
               (sp.Gia * cth.SoLuong) AS ThanhTien
        FROM GioHang gh
        JOIN ChiTietGioHang cth ON gh.MaGioHang = cth.MaGioHang
        JOIN SanPham sp ON sp.MaSP = cth.MaSP
        WHERE gh.MaND = @MaND";

            using (SqlConnection conn = new SqlConnection(stcn))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaND", Session["MaND"]);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    gvGioHang.DataSource = dt;
                    gvGioHang.DataBind();

                    plcGioHang.Visible = true;
                    lblThongBao.Visible = false;
                }
                else
                {
                    gvGioHang.DataSource = null;
                    gvGioHang.DataBind();

                    plcGioHang.Visible = false;
                    lblThongBao.Visible = true;
                    lblThongBao.Text = "Không có sản phẩm trong giỏ hàng.";
                }
            }
        }


        protected void gvGioHang_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string maSP = e.CommandArgument.ToString();
            if (Session["MaND"] == null) return;

            string maND = Session["MaND"].ToString();

            if (e.CommandName == "Xoa")
            {
                using (SqlConnection conn = new SqlConnection(stcn))
                {
                    conn.Open();
                    string query = @"
                        DELETE FROM ChiTietGioHang 
                        WHERE MaSP = @MaSP AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    cmd.Parameters.AddWithValue("@MaND", maND);
                    cmd.ExecuteNonQuery();
                }

                LoadGioHang();
            }
        }

        protected void gvGioHang_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvGioHang.Rows[e.RowIndex];
            string maSP = gvGioHang.DataKeys[e.RowIndex].Value.ToString();
            TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");
            int soLuongMoi = int.Parse(txtSoLuong.Text);
            string maND = Session["MaND"].ToString();

            using (SqlConnection conn = new SqlConnection(stcn))
            {
                conn.Open();
                string query = @"
                    UPDATE ChiTietGioHang
                    SET SoLuong = @SoLuong
                    WHERE MaSP = @MaSP AND MaGH = (SELECT MaGH FROM GioHang WHERE MaND = @MaND)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@MaND", maND);
                cmd.ExecuteNonQuery();
            }

            gvGioHang.EditIndex = -1;
            LoadGioHang();
        }

        protected void gvGioHang_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvGioHang.EditIndex = e.NewEditIndex;
            LoadGioHang();
        }

        protected void gvGioHang_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvGioHang.EditIndex = -1;
            LoadGioHang();
        }
        protected void btnXoaChon_Click(object sender, EventArgs e)
        {
            string maND = Session["MaND"]?.ToString();
            if (maND == null) return;

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkXoa");
                if (chk != null && chk.Checked)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex].Value.ToString();
                    using (SqlConnection conn = new SqlConnection(stcn))
                    {
                        conn.Open();
                        string sql = @"DELETE FROM ChiTietGioHang 
                               WHERE MaSP = @MaSP AND MaGioHang = 
                                   (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaSP", maSP);
                        cmd.Parameters.AddWithValue("@MaND", maND);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            LoadGioHang();
        }
        protected void btnMuaChon_Click(object sender, EventArgs e)
        {
            DataTable dtMua = new DataTable();
            dtMua.Columns.Add("MaSP");
            dtMua.Columns.Add("TenSP");
            dtMua.Columns.Add("Gia", typeof(decimal));
            dtMua.Columns.Add("SoLuong", typeof(int));

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkXoa");
                if (chk != null && chk.Checked)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex].Value.ToString();
                    string tenSP = row.Cells[2].Text;
                    decimal gia = Convert.ToDecimal(gvGioHang.DataKeys[row.RowIndex].Values["Gia"]);
                    TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");
                    int soLuong = int.Parse(txtSoLuong.Text);

                    dtMua.Rows.Add(maSP, tenSP, gia, soLuong);
                }
            }

            if (dtMua.Rows.Count > 0)
            {
                Session["GioHangMua"] = dtMua;
                Response.Redirect("~/page/DonHang.aspx");
            }
        }

        protected void btnCapNhatGioHang_Click(object sender, EventArgs e)
        {
            if (Session["MaND"] == null) return;
            string maND = Session["MaND"].ToString();

            foreach (GridViewRow row in gvGioHang.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkXoa");
                TextBox txtSoLuong = (TextBox)row.FindControl("txtSoLuong");

                if (chk != null && txtSoLuong != null)
                {
                    string maSP = gvGioHang.DataKeys[row.RowIndex]["MaSP"].ToString();
                    int soLuong;

                    if (int.TryParse(txtSoLuong.Text.Trim(), out soLuong) && soLuong > 0)
                    {
                        using (SqlConnection conn = new SqlConnection(stcn))
                        {
                            conn.Open();
                            string query = @"
                        UPDATE ChiTietGioHang
                        SET SoLuong = @SoLuong
                        WHERE MaSP = @MaSP AND MaGioHang = (SELECT MaGioHang FROM GioHang WHERE MaND = @MaND)";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmd.Parameters.AddWithValue("@MaSP", maSP);
                            cmd.Parameters.AddWithValue("@MaND", maND);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            LoadGioHang(); // Reload để cập nhật lại dữ liệu và tính lại thành tiền
        }

    }
}
