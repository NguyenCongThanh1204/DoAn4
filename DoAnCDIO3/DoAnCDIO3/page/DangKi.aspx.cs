using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnCDIO3.Content
{
    public partial class DangKi : System.Web.UI.Page
    {
        
        string stcn = @"Data Source=LAPTOP-0AQCT8GT\SQLEXPRESS;Initial Catalog=QLBanGiay;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Auth_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "SignUp")
            {
                string hoTen = txtHoTen.Text.Trim();
                string email = txtEmail.Text.Trim();
                string matKhau = txtPassword.Text.Trim();

                using (SqlConnection conn = new SqlConnection(stcn))
                {
                    conn.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM NguoiDung WHERE Email = @Email";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Email", email);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        
                        Response.Write("<script>alert('Email đã tồn tại. Vui lòng dùng email khác.');</script>");
                    }
                    else
                    {
                        
                        string maPQ = "PQ03";

                        
                        string insertQuery = "INSERT INTO NguoiDung (HoTen, Email, MatKhau, MaQuyen) VALUES (@HoTen, @Email, @MatKhau, @MaQuyen)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@HoTen", hoTen);
                        insertCmd.Parameters.AddWithValue("@Email", email);
                        insertCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                        insertCmd.Parameters.AddWithValue("@MaQuyen", maPQ);

                        int result = insertCmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            Response.Write("<script>alert('Đăng ký thành công! Vui lòng đăng nhập.'); window.location='DangNhap.aspx';</script>");
                        }
                        else
                        {
                            Response.Write("<script>alert('Đăng ký thất bại. Vui lòng thử lại.');</script>");
                        }
                    }
                }
            }
        }

        protected void lnkLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/page/DangNhap.aspx");
        }
    }
}
