namespace Bai03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblPhim = new System.Windows.Forms.Label();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.lblManHinh = new System.Windows.Forms.Label();
            this.panelSoDoGhe = new System.Windows.Forms.Panel();
            this.lblTieuDeGhe = new System.Windows.Forms.Label();
            this.lblGheDaChon = new System.Windows.Forms.Label();
            this.lblTieuDeTien = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuyChon = new System.Windows.Forms.Button();
            this.pnlTrong = new System.Windows.Forms.Panel();
            this.lblTrong = new System.Windows.Forms.Label();
            this.pnlDangChon = new System.Windows.Forms.Panel();
            this.lblDangChon = new System.Windows.Forms.Label();
            this.pnlDaBan = new System.Windows.Forms.Panel();
            this.lblDaBan = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // lblPhim
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Location = new System.Drawing.Point(20, 23);
            this.lblPhim.Size = new System.Drawing.Size(45, 15);
            this.lblPhim.TabIndex = 0;
            this.lblPhim.AutoSize = true;
            this.lblPhim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhim.Text = "Phim:";
            // cboPhim
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.Location = new System.Drawing.Point(80, 20);
            this.cboPhim.Size = new System.Drawing.Size(300, 23);
            this.cboPhim.TabIndex = 1;
            this.cboPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhim.SelectedIndexChanged += new System.EventHandler(this.cboPhim_SelectedIndexChanged);
            // lblManHinh
            this.lblManHinh.Name = "lblManHinh";
            this.lblManHinh.Location = new System.Drawing.Point(20, 65);
            this.lblManHinh.Size = new System.Drawing.Size(426, 25);
            this.lblManHinh.TabIndex = 2;
            this.lblManHinh.Text = "MÀN HÌNH";
            this.lblManHinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblManHinh.BackColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblManHinh.ForeColor = System.Drawing.Color.White;
            this.lblManHinh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            // panelSoDoGhe
            this.panelSoDoGhe.Name = "panelSoDoGhe";
            this.panelSoDoGhe.Location = new System.Drawing.Point(20, 100);
            this.panelSoDoGhe.Size = new System.Drawing.Size(432, 230);
            this.panelSoDoGhe.TabIndex = 3;
            // lblTieuDeGhe
            this.lblTieuDeGhe.Name = "lblTieuDeGhe";
            this.lblTieuDeGhe.Location = new System.Drawing.Point(490, 100);
            this.lblTieuDeGhe.Size = new System.Drawing.Size(90, 15);
            this.lblTieuDeGhe.TabIndex = 4;
            this.lblTieuDeGhe.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTieuDeGhe.AutoSize = true;
            this.lblTieuDeGhe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeGhe.Text = "Ghế đã chọn:";
            // lblGheDaChon
            this.lblGheDaChon.Name = "lblGheDaChon";
            this.lblGheDaChon.Location = new System.Drawing.Point(490, 122);
            this.lblGheDaChon.Size = new System.Drawing.Size(210, 45);
            this.lblGheDaChon.TabIndex = 5;
            this.lblGheDaChon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblGheDaChon.Text = "(chưa chọn ghế nào)";
            // lblTieuDeTien
            this.lblTieuDeTien.Name = "lblTieuDeTien";
            this.lblTieuDeTien.Location = new System.Drawing.Point(490, 200);
            this.lblTieuDeTien.Size = new System.Drawing.Size(70, 15);
            this.lblTieuDeTien.TabIndex = 6;
            this.lblTieuDeTien.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTieuDeTien.AutoSize = true;
            this.lblTieuDeTien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeTien.Text = "Tổng tiền:";
            // lblTongTien
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Location = new System.Drawing.Point(488, 220);
            this.lblTongTien.Size = new System.Drawing.Size(210, 35);
            this.lblTongTien.TabIndex = 7;
            this.lblTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTongTien.Text = "0đ";
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            // btnXacNhan
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Location = new System.Drawing.Point(490, 285);
            this.btnXacNhan.Size = new System.Drawing.Size(210, 45);
            this.btnXacNhan.TabIndex = 8;
            this.btnXacNhan.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnXacNhan.Text = "Xác nhận đặt vé";
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // btnHuyChon
            this.btnHuyChon.Name = "btnHuyChon";
            this.btnHuyChon.Location = new System.Drawing.Point(490, 340);
            this.btnHuyChon.Size = new System.Drawing.Size(210, 45);
            this.btnHuyChon.TabIndex = 9;
            this.btnHuyChon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnHuyChon.Text = "Hủy chọn ghế";
            this.btnHuyChon.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnHuyChon.ForeColor = System.Drawing.Color.White;
            this.btnHuyChon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyChon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHuyChon.UseVisualStyleBackColor = false;
            this.btnHuyChon.Click += new System.EventHandler(this.btnHuyChon_Click);
            // pnlTrong
            this.pnlTrong.Name = "pnlTrong";
            this.pnlTrong.Location = new System.Drawing.Point(20, 385);
            this.pnlTrong.Size = new System.Drawing.Size(18, 18);
            this.pnlTrong.TabIndex = 10;
            this.pnlTrong.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlTrong.BackColor = System.Drawing.Color.White;
            this.pnlTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblTrong
            this.lblTrong.Name = "lblTrong";
            this.lblTrong.Location = new System.Drawing.Point(45, 386);
            this.lblTrong.Size = new System.Drawing.Size(50, 15);
            this.lblTrong.TabIndex = 11;
            this.lblTrong.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTrong.AutoSize = true;
            this.lblTrong.Text = "Trống";
            // pnlDangChon
            this.pnlDangChon.Name = "pnlDangChon";
            this.pnlDangChon.Location = new System.Drawing.Point(130, 385);
            this.pnlDangChon.Size = new System.Drawing.Size(18, 18);
            this.pnlDangChon.TabIndex = 12;
            this.pnlDangChon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlDangChon.BackColor = System.Drawing.Color.Gold;
            this.pnlDangChon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblDangChon
            this.lblDangChon.Name = "lblDangChon";
            this.lblDangChon.Location = new System.Drawing.Point(155, 386);
            this.lblDangChon.Size = new System.Drawing.Size(50, 15);
            this.lblDangChon.TabIndex = 13;
            this.lblDangChon.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblDangChon.AutoSize = true;
            this.lblDangChon.Text = "Đang chọn";
            // pnlDaBan
            this.pnlDaBan.Name = "pnlDaBan";
            this.pnlDaBan.Location = new System.Drawing.Point(260, 385);
            this.pnlDaBan.Size = new System.Drawing.Size(18, 18);
            this.pnlDaBan.TabIndex = 14;
            this.pnlDaBan.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlDaBan.BackColor = System.Drawing.Color.IndianRed;
            this.pnlDaBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblDaBan
            this.lblDaBan.Name = "lblDaBan";
            this.lblDaBan.Location = new System.Drawing.Point(285, 386);
            this.lblDaBan.Size = new System.Drawing.Size(50, 15);
            this.lblDaBan.TabIndex = 15;
            this.lblDaBan.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblDaBan.AutoSize = true;
            this.lblDaBan.Text = "Đã bán";
            this.Controls.Add(this.lblPhim);
            this.Controls.Add(this.cboPhim);
            this.Controls.Add(this.lblManHinh);
            this.Controls.Add(this.panelSoDoGhe);
            this.Controls.Add(this.lblTieuDeGhe);
            this.Controls.Add(this.lblGheDaChon);
            this.Controls.Add(this.lblTieuDeTien);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuyChon);
            this.Controls.Add(this.pnlTrong);
            this.Controls.Add(this.lblTrong);
            this.Controls.Add(this.pnlDangChon);
            this.Controls.Add(this.lblDangChon);
            this.Controls.Add(this.pnlDaBan);
            this.Controls.Add(this.lblDaBan);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 420);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(736, 459);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt Vé Xem Phim";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.Label lblManHinh;
        private System.Windows.Forms.Panel panelSoDoGhe;
        private System.Windows.Forms.Label lblTieuDeGhe;
        private System.Windows.Forms.Label lblGheDaChon;
        private System.Windows.Forms.Label lblTieuDeTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuyChon;
        private System.Windows.Forms.Panel pnlTrong;
        private System.Windows.Forms.Label lblTrong;
        private System.Windows.Forms.Panel pnlDangChon;
        private System.Windows.Forms.Label lblDangChon;
        private System.Windows.Forms.Panel pnlDaBan;
        private System.Windows.Forms.Label lblDaBan;
    }
}
