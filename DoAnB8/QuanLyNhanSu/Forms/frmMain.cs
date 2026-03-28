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
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Forms
{
    public partial class frmMain : Form
    {
        QLNSDbContext context = new QLNSDbContext();

        // Các biến lưu thông tin đăng nhập để dùng cho toàn bộ hệ thống
        public static string hoVaTenNhanVien = "";
        public static string quyenHan = "";
        public frmMain()
        {
            frmFLash flash = new frmFLash();
            flash.ShowDialog();
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap(); // Khóa các chức năng khi mới mở
            HienThiDangNhap(); // Gọi bảng đăng nhập
        }
        public void ChuaDangNhap()
        {
            // Vô hiệu hóa Menu
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;
            mnuNhanVien.Enabled = mnuPhongBan.Enabled = mnuChucVu.Enabled = false;
            mnuLuong.Enabled = mnuBangLuong.Enabled = mnuChamCOng.Enabled = false;
            mnuThongKe.Enabled = mnuHDSD.Enabled = false;

            // Vô hiệu hóa Nút ToolStrip
            btnDangNhap.Enabled = true;
            btnDangXuat.Enabled = btnNhanVien.Enabled = btnPhongBan.Enabled = false;
            btnChucVu.Enabled = btnChamCong.Enabled = btnLuong.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        // 2. PHÂN QUYỀN QUẢN LÝ (ADMIN)
        public void QuyenQuanLy()
        {
            SetMenuState(true); // Mở tất cả
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }

        // 3. PHÂN QUYỀN NHÂN VIÊN (USER)
        public void QuyenNhanVien()
        {
            SetMenuState(true);
            // Khóa các chức năng nhạy cảm đối với nhân viên thường
            mnuTaiKhoan.Enabled = btnTaiKhoan.Enabled = false;
            mnuChucVu.Enabled = btnChucVu.Enabled = false;
            mnuLuong.Enabled = btnLuong.Enabled = false;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        // Hàm phụ trợ để bật/tắt nhanh menu
        private void SetMenuState(bool state)
        {
            foreach (ToolStripItem item in menuStrip.Items) item.Enabled = state;
            foreach (ToolStripItem item in toolStrip1.Items) item.Enabled = state;
            mnuDangNhap.Enabled = btnDangNhap.Enabled = !state;
            mnuDangXuat.Enabled = btnDangXuat.Enabled = state;
        }

        // 4. XỬ LÝ ĐĂNG NHẬP (KHỚP VỚI BCRYPT)
        private void HienThiDangNhap()
        {
            using (frmDangNhap fLogin = new frmDangNhap())
            {
                if (fLogin.ShowDialog() == DialogResult.OK)
                {
                    string user = fLogin.txtTenDangNhap.Text.Trim();
                    string pass = fLogin.txtMatKhau.Text.Trim();

                    var tk = context.TaiKhoans.SingleOrDefault(r => r.TenDangNhap == user);

                    if (tk != null && tk.MatKhau.Trim()==pass)
                    {
                        hoVaTenNhanVien = tk.HoTen;
                        quyenHan = tk.QuyenHan;

                        if (quyenHan == "Admin") QuyenQuanLy();
                        else QuyenNhanVien();
                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        HienThiDangNhap(); // Bắt đăng nhập lại
                    }
                }
                else
                {
                    // Nếu bấm hủy bỏ ở form đăng nhập thì khóa máy lại
                    ChuaDangNhap();
                }
            }
        }

        // 5. MỞ CÁC FORM CON (Sử dụng cách tối ưu tránh mở nhiều bản sao)
        private void ShowChildForm<T>() where T : Form, new()
        {
            Form frm = this.MdiChildren.FirstOrDefault(f => f is T);
            if (frm == null)
            {
                frm = new T();
                frm.MdiParent = this;
                frm.Show();
            }
            else frm.Activate();
        }

        // Gán sự kiện cho các nút (Ví dụ)
        private void mnuNhanVien_Click(object sender, EventArgs e) => ShowChildForm<frmNhanVien>();
        private void mnuPhongBan_Click(object sender, EventArgs e) => ShowChildForm<frmPhongBan>();
        private void mnuTaiKhoan_Click(object sender, EventArgs e) => ShowChildForm<frmTaiKhoan>();

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren) child.Close();
            ChuaDangNhap();
            HienThiDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Application.Exit();
        private void mnuHDSD_Click(object sender, EventArgs e)
        {
            ShowChildForm<frmHelp>(); 
        }
    }

}
