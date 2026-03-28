using QuanLyNhanSu.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;
namespace QuanLyNhanSu.Forms
{
    public partial class frmDangNhap : Form
    {
        // Khởi tạo context để kết nối DB
        QLNSDbContext context = new QLNSDbContext();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            // 1. Kiểm tra trống
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Thông báo");
                return;
            }

            // 2. Kiểm tra trong Database
            try
            {
                var taiKhoan = context.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == user);

                // Nếu tìm thấy tài khoản và mật khẩu khớp (đã mã hóa)
                if (taiKhoan != null && BC.Verify(pass, taiKhoan.MatKhau))
                {
                    MessageBox.Show("Đăng nhập thành công! Chào " + taiKhoan.HoTen, "Thành công");

                    // Lưu thông tin người dùng vào frmMain để phân quyền
                    frmMain.hoVaTenNhanVien = taiKhoan.HoTen;
                    frmMain.quyenHan = taiKhoan.QuyenHan;

                    // Trả về kết quả OK và đóng form
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtMatKhau_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        // Tương tự cho ô Tên đăng nhập (để người dùng nhấn Enter lúc nào cũng được)
        private void txtTenDangNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMatKhau.Focus();
            }
        }
    }
}
