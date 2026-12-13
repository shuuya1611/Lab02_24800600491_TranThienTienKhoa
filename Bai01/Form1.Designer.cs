using System.Drawing;
using System.Windows.Forms;

namespace Bai01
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
            label1 = new Label();
            txtSoThu1 = new TextBox();
            label2 = new Label();
            txtSoThu2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            label3 = new Label();
            label5 = new Label();
            lstLichSu = new ListBox();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 21);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // txtSoThu1
            // 
            txtSoThu1.Location = new Point(120, 18);
            txtSoThu1.Name = "txtSoThu1";
            txtSoThu1.Size = new Size(301, 23);
            txtSoThu1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 61);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Số thứ 2:";
            // 
            // txtSoThu2
            // 
            txtSoThu2.Location = new Point(120, 58);
            txtSoThu2.Name = "txtSoThu2";
            txtSoThu2.Size = new Size(301, 23);
            txtSoThu2.TabIndex = 3;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(58, 106);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(75, 37);
            btnCong.TabIndex = 4;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(154, 106);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(75, 37);
            btnTru.TabIndex = 5;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(252, 106);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(75, 37);
            btnNhan.TabIndex = 6;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(346, 106);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(75, 37);
            btnChia.TabIndex = 7;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(306, 165);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(115, 25);
            btnXoaLichSu.TabIndex = 8;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 169);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 9;
            label3.Text = "Kết quả:";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = Color.Blue;
            lblKetQua.Location = new Point(120, 169);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 15);
            lblKetQua.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 206);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 11;
            label5.Text = "Lịch sử tính toán:";
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.ItemHeight = 15;
            lstLichSu.Location = new Point(58, 230);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(363, 124);
            lstLichSu.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 380);
            Controls.Add(lstLichSu);
            Controls.Add(label5);
            Controls.Add(lblKetQua);
            Controls.Add(label3);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSoThu2);
            Controls.Add(label2);
            Controls.Add(txtSoThu1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Máy Tính 4 Phép Tính";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSoThu1;
        private Label label2;
        private TextBox txtSoThu2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoaLichSu;
        private Label label3;
        private Label label5;
        private ListBox lstLichSu;
        private Label lblKetQua;
    }
}