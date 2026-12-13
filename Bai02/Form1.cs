using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai02
{
    public partial class Form1 : Form
    {
        // Danh sách luôn chứa đầy đủ sinh viên
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        // Sinh viên đang được chọn để sửa/xóa (null = chưa chọn)
        private SinhVien svDangChon = null;

        public Form1()
        {
            InitializeComponent();
            dgvSinhVien.AutoGenerateColumns = false;
            colNgaySinh.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            colDiemTB.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            Shown += (s, e) => dgvSinhVien.ClearSelection();   // không tự chọn dòng đầu
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuMau();
            KhoiTaoComboBoxKhoa();
            XoaONhap();
            LoadDanhSach();
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.Items.Clear();
            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.Items.Add("Kỹ thuật Công trình");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Dược");
            cboKhoa.SelectedIndex = 0;
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });
        }

        // Lọc theo từ khóa rồi đổ lên DataGridView
        private void LoadDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            List<SinhVien> ketQua = danhSachSV
                .Where(sv => tuKhoa == ""
                    || Chua(sv.MaSV, tuKhoa)
                    || Chua(sv.HoTen, tuKhoa)
                    || Chua(sv.Khoa, tuKhoa))
                .ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = ketQua;
            dgvSinhVien.ClearSelection();

            if (svDangChon != null)
            {
                int viTri = ketQua.IndexOf(svDangChon);
                if (viTri >= 0)
                    dgvSinhVien.Rows[viTri].Selected = true;
                else
                    XoaONhap();   // dòng đang chọn đã bị ẩn hoặc bị xóa
            }

            CapNhatThongKe();
        }

        private static bool Chua(string chuoi, string tuKhoa)
        {
            return chuoi.IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void CapNhatThongKe()
        {
            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";

            var theoKhoa = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(nhom => $"{nhom.Key}: {nhom.Count()}");
            lblThongKe.Text = "Theo khoa:  " + string.Join("  |  ", theoKhoa);
        }

        private void XoaONhap()
        {
            svDangChon = null;
            txtMaSV.ReadOnly = false;
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;
            dgvSinhVien.ClearSelection();
        }

        private void BaoLoi(string thongBao, Control oLoi)
        {
            MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oLoi.Focus();
        }

        // Kiểm tra dữ liệu dùng chung cho Thêm và Cập nhật
        private bool KiemTraDuLieu(out double? diemTB)
        {
            diemTB = null;

            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                BaoLoi("Mã SV không được để trống!", txtMaSV);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                BaoLoi("Họ tên không được để trống!", txtHoTen);
                return false;
            }
            if (cboKhoa.SelectedItem == null)
            {
                BaoLoi("Vui lòng chọn Khoa!", cboKhoa);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                // Chấp nhận cả 8.5 và 8,5
                string chuoiDiem = txtDiemTB.Text.Trim().Replace(',', '.');
                if (!double.TryParse(chuoiDiem, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double diem)
                    || !(diem >= 0 && diem <= 10))
                {
                    BaoLoi("Điểm TB phải là số trong khoảng 0 - 10!", txtDiemTB);
                    return false;
                }
                diemTB = diem;
            }
            return true;
        }

        private void GanThongTin(SinhVien sv, double? diemTB)
        {
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value.Date;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.Khoa = cboKhoa.SelectedItem.ToString();
            sv.DiemTB = diemTB;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out double? diemTB))
                return;

            string maSV = txtMaSV.Text.Trim();
            if (danhSachSV.Any(x => string.Equals(x.MaSV, maSV, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã SV đã tồn tại!", txtMaSV);
                return;
            }

            SinhVien sv = new SinhVien { MaSV = maSV };
            GanThongTin(sv, diemTB);
            danhSachSV.Add(sv);

            txtTimKiem.Clear();
            XoaONhap();
            LoadDanhSach();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMaSV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                BaoLoi("Vui lòng chọn sinh viên cần sửa!", dgvSinhVien);
                return;
            }
            if (!KiemTraDuLieu(out double? diemTB))
                return;

            GanThongTin(svDangChon, diemTB);
            LoadDanhSach();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                BaoLoi("Vui lòng chọn sinh viên cần xóa!", dgvSinhVien);
                return;
            }

            DialogResult traLoi = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên \"{svDangChon.HoTen}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes)
                return;

            danhSachSV.Remove(svDangChon);
            XoaONhap();
            LoadDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaONhap();
            txtTimKiem.Clear();
            LoadDanhSach();
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                DoDuLieuLenONhap(dgvSinhVien.Rows[e.RowIndex]);
        }

        // Chọn dòng bằng phím mũi tên cũng đổ dữ liệu lên ô nhập
        private void dgvSinhVien_KeyUp(object sender, KeyEventArgs e)
        {
            if (dgvSinhVien.CurrentRow != null && dgvSinhVien.CurrentRow.Selected)
                DoDuLieuLenONhap(dgvSinhVien.CurrentRow);
        }

        private void DoDuLieuLenONhap(DataGridViewRow dong)
        {
            if (!(dong.DataBoundItem is SinhVien sv))
                return;

            svDangChon = sv;
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;   // Mã SV là khóa, không cho sửa
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        }
    }
}
