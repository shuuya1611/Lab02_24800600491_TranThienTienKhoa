using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai03
{
    public partial class Form1 : Form
    {
        private const int SO_HANG = 5;
        private const int SO_COT = 8;
        private const int GIA_VE = 80000;
        private const int TOI_DA = 8;

        private const string TRONG = "Trong";
        private const string DANG_CHON = "DangChon";
        private const string DA_BAN = "DaBan";

        private readonly Color MAU_TRONG = Color.White;
        private readonly Color MAU_DANG_CHON = Color.Gold;
        private readonly Color MAU_DA_BAN = Color.IndianRed;

        // Ghế đang chọn, giữ đúng thứ tự người dùng bấm
        private readonly List<Button> gheDangChon = new List<Button>();

        private int phimHienTai = 0;
        private bool dangTraLaiPhim = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TaoSoDoGhe();

            cboPhim.Items.Add("Avatar: Dòng Chảy Của Cát");
            cboPhim.Items.Add("Người Nhện: Đa Vũ Trụ");
            cboPhim.Items.Add("Elio");
            cboPhim.Items.Add("Lật Mặt 8");
            dangTraLaiPhim = true;      // lần gán đầu tiên không reset sơ đồ
            cboPhim.SelectedIndex = 0;
            dangTraLaiPhim = false;

            // Ghế đã bán mẫu
            foreach (Button ghe in panelSoDoGhe.Controls.OfType<Button>())
            {
                if (ghe.Text == "A1" || ghe.Text == "B2")
                    DatTrangThai(ghe, DA_BAN);
            }

            CapNhatThongTin();
        }

        // Sinh 40 ghế A1 -> E8, dùng chung 1 hàm Click
        private void TaoSoDoGhe()
        {
            // Tính theo kích thước Panel để không bị lệch khi Windows phóng 125%, 150%
            int oRong = panelSoDoGhe.ClientSize.Width / SO_COT;
            int oCao = panelSoDoGhe.ClientSize.Height / SO_HANG;

            for (int hang = 0; hang < SO_HANG; hang++)
            {
                for (int cot = 0; cot < SO_COT; cot++)
                {
                    Button btnGhe = new Button();
                    btnGhe.Text = $"{(char)('A' + hang)}{cot + 1}";
                    btnGhe.Size = new Size(oRong - 6, oCao - 6);
                    btnGhe.Location = new Point(cot * oRong, hang * oCao);
                    btnGhe.FlatStyle = FlatStyle.Flat;
                    btnGhe.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                    DatTrangThai(btnGhe, TRONG);
                    btnGhe.Click += btnGhe_Click;
                    panelSoDoGhe.Controls.Add(btnGhe);
                }
            }
        }

        // Tag lưu trạng thái, màu nền đi theo trạng thái
        private void DatTrangThai(Button ghe, string trangThai)
        {
            ghe.Tag = trangThai;
            ghe.BackColor = trangThai == DA_BAN ? MAU_DA_BAN
                          : trangThai == DANG_CHON ? MAU_DANG_CHON
                          : MAU_TRONG;
            ghe.ForeColor = trangThai == DA_BAN ? Color.White : Color.Black;
        }

        private void btnGhe_Click(object sender, EventArgs e)
        {
            Button ghe = (Button)sender;
            string trangThai = (string)ghe.Tag;

            if (trangThai == DA_BAN)
            {
                MessageBox.Show("Ghế đã được đặt!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (trangThai == DANG_CHON)
            {
                DatTrangThai(ghe, TRONG);
                gheDangChon.Remove(ghe);
            }
            else
            {
                if (gheDangChon.Count >= TOI_DA)
                {
                    MessageBox.Show($"Mỗi lượt đặt tối đa {TOI_DA} ghế!", "Vượt giới hạn",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DatTrangThai(ghe, DANG_CHON);
                gheDangChon.Add(ghe);
            }

            CapNhatThongTin();
        }

        private string DanhSachGhe()
        {
            return string.Join(", ", gheDangChon.Select(g => g.Text));
        }

        private string TongTien()
        {
            return (gheDangChon.Count * GIA_VE).ToString("N0", CultureInfo.InvariantCulture) + "đ";
        }

        private void CapNhatThongTin()
        {
            lblGheDaChon.Text = gheDangChon.Count == 0 ? "(chưa chọn ghế nào)" : DanhSachGhe();
            lblTongTien.Text = TongTien();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult traLoi = MessageBox.Show(
                $"Xác nhận đặt {gheDangChon.Count} ghế: {DanhSachGhe()}, tổng {TongTien()}?",
                "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes)
                return;

            foreach (Button ghe in gheDangChon)
                DatTrangThai(ghe, DA_BAN);
            gheDangChon.Clear();
            CapNhatThongTin();

            MessageBox.Show("Đặt vé thành công! Chúc bạn xem phim vui vẻ.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHuyChon_Click(object sender, EventArgs e)
        {
            // Chỉ reset ghế đang chọn, không đụng ghế đã bán
            foreach (Button ghe in panelSoDoGhe.Controls.OfType<Button>())
            {
                if ((string)ghe.Tag == DANG_CHON)
                    DatTrangThai(ghe, TRONG);
            }
            gheDangChon.Clear();
            CapNhatThongTin();
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTraLaiPhim || cboPhim.SelectedIndex == phimHienTai)
                return;

            if (gheDangChon.Count > 0)
            {
                DialogResult traLoi = MessageBox.Show(
                    "Bạn đang chọn ghế dở dang. Đổi phim sẽ mất lựa chọn, tiếp tục?",
                    "Xác nhận đổi phim", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (traLoi != DialogResult.Yes)
                {
                    dangTraLaiPhim = true;
                    cboPhim.SelectedIndex = phimHienTai;
                    dangTraLaiPhim = false;
                    return;
                }
            }

            phimHienTai = cboPhim.SelectedIndex;

            // Đổi phim = suất chiếu khác: reset toàn bộ sơ đồ
            foreach (Button ghe in panelSoDoGhe.Controls.OfType<Button>())
                DatTrangThai(ghe, TRONG);
            gheDangChon.Clear();
            CapNhatThongTin();
        }
    }
}
