using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bai01
{
    public partial class Form1 : Form
    {
        private List<string> lichSu = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPhepTinh_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(txtSoThu1.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoThu1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoThu2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoThu2.Focus();
                return;
            }

            // 2. Kiểm tra định dạng số
            if (!double.TryParse(txtSoThu1.Text, out double so1))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoThu1.Focus();
                txtSoThu1.SelectAll();
                return;
            }

            if (!double.TryParse(txtSoThu2.Text, out double so2))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoThu2.Focus();
                txtSoThu2.SelectAll();
                return;
            }

            // 3. Xác định phép tính từ nút vừa bấm
            Button btnDuocBam = (Button)sender;
            string kyHieu = btnDuocBam.Text;
            double ketQua = 0;

            switch (kyHieu)
            {
                case "+":
                    ketQua = so1 + so2;
                    break;
                case "-":
                    ketQua = so1 - so2;
                    break;
                case "x":
                case "X":
                    ketQua = so1 * so2;
                    break;
                case "÷":
                case "/":
                    if (so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi tính toán",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtSoThu2.Focus();
                        txtSoThu2.SelectAll();
                        return;
                    }
                    ketQua = so1 / so2;
                    break;
            }

            // 4. Hiển thị kết quả và lưu lịch sử (mới nhất lên đầu)
            string dongLichSu = $"{so1} {kyHieu} {so2} = {ketQua}";
            lblKetQua.Text = dongLichSu;

            lichSu.Add(dongLichSu);
            lstLichSu.Items.Insert(0, dongLichSu);
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show("Chưa có lịch sử để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult chon = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa toàn bộ lịch sử tính toán?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (chon == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichSu.Items.Clear();
                lblKetQua.Text = "";
            }
        }
    }
}