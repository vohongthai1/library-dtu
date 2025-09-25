using System;
using System.Web.UI;

namespace ThuVienDTU
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra kết nối database
                try
                {
                    LopKetNoi kn = new LopKetNoi();
                    if (!kn.TestConnection())
                    {
                        // Hiển thị thông báo lỗi kết nối database nếu cần
                        Response.Write("<script>console.log('Lỗi kết nối database');</script>");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"<script>console.log('Database Error: {ex.Message}');</script>");
                }
            }
        }
    }
}