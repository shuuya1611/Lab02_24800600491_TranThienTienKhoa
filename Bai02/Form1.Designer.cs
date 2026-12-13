namespace Bai02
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
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.rdoNam = new System.Windows.Forms.RadioButton();
            this.rdoNu = new System.Windows.Forms.RadioButton();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.txtDiemTB = new System.Windows.Forms.TextBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblThongKe = new System.Windows.Forms.Label();
            this.colMaSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiemTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();
            // grpThongTin
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(20, 12);
            this.grpThongTin.Size = new System.Drawing.Size(740, 155);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.grpThongTin.Text = "Thông tin sinh viên";
            this.grpThongTin.TabStop = false;
            // lblMaSV
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Location = new System.Drawing.Point(18, 35);
            this.lblMaSV.Size = new System.Drawing.Size(75, 15);
            this.lblMaSV.TabIndex = 0;
            this.lblMaSV.AutoSize = true;
            this.lblMaSV.Text = "Mã SV:";
            // txtMaSV
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Location = new System.Drawing.Point(95, 31);
            this.txtMaSV.Size = new System.Drawing.Size(135, 23);
            this.txtMaSV.TabIndex = 1;
            // lblHoTen
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Location = new System.Drawing.Point(260, 35);
            this.lblHoTen.Size = new System.Drawing.Size(75, 15);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Text = "Họ và tên:";
            // txtHoTen
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Location = new System.Drawing.Point(340, 31);
            this.txtHoTen.Size = new System.Drawing.Size(220, 23);
            this.txtHoTen.TabIndex = 3;
            // lblNgaySinh
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Location = new System.Drawing.Point(18, 75);
            this.lblNgaySinh.Size = new System.Drawing.Size(75, 15);
            this.lblNgaySinh.TabIndex = 4;
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Text = "Ngày sinh:";
            // dtpNgaySinh
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Location = new System.Drawing.Point(95, 71);
            this.dtpNgaySinh.Size = new System.Drawing.Size(135, 23);
            this.dtpNgaySinh.TabIndex = 5;
            this.dtpNgaySinh.CustomFormat = "dd'/'MM'/'yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // lblGioiTinh
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Location = new System.Drawing.Point(260, 75);
            this.lblGioiTinh.Size = new System.Drawing.Size(75, 15);
            this.lblGioiTinh.TabIndex = 6;
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Text = "Giới tính:";
            // rdoNam
            this.rdoNam.Name = "rdoNam";
            this.rdoNam.Location = new System.Drawing.Point(340, 73);
            this.rdoNam.Size = new System.Drawing.Size(55, 19);
            this.rdoNam.TabIndex = 7;
            this.rdoNam.Text = "Nam";
            this.rdoNam.Checked = true;
            // rdoNu
            this.rdoNu.Name = "rdoNu";
            this.rdoNu.Location = new System.Drawing.Point(400, 73);
            this.rdoNu.Size = new System.Drawing.Size(45, 19);
            this.rdoNu.TabIndex = 8;
            this.rdoNu.Text = "Nữ";
            // lblDiemTB
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Location = new System.Drawing.Point(465, 75);
            this.lblDiemTB.Size = new System.Drawing.Size(75, 15);
            this.lblDiemTB.TabIndex = 9;
            this.lblDiemTB.AutoSize = true;
            this.lblDiemTB.Text = "Điểm TB:";
            // txtDiemTB
            this.txtDiemTB.Name = "txtDiemTB";
            this.txtDiemTB.Location = new System.Drawing.Point(530, 71);
            this.txtDiemTB.Size = new System.Drawing.Size(70, 23);
            this.txtDiemTB.TabIndex = 10;
            // lblKhoa
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Location = new System.Drawing.Point(18, 115);
            this.lblKhoa.Size = new System.Drawing.Size(75, 15);
            this.lblKhoa.TabIndex = 11;
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Text = "Khoa:";
            // cboKhoa
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Location = new System.Drawing.Point(95, 111);
            this.cboKhoa.Size = new System.Drawing.Size(240, 23);
            this.cboKhoa.TabIndex = 12;
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnThem
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(20, 180);
            this.btnThem.Size = new System.Drawing.Size(100, 35);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "➕ Thêm";
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // btnSua
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(130, 180);
            this.btnSua.Size = new System.Drawing.Size(100, 35);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "✎ Cập nhật";
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // btnXoa
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(240, 180);
            this.btnXoa.Size = new System.Drawing.Size(100, 35);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "✕ Xóa";
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // btnLamMoi
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Location = new System.Drawing.Point(350, 180);
            this.btnLamMoi.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "↺ Làm mới";
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // lblTimKiem
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Location = new System.Drawing.Point(20, 233);
            this.lblTimKiem.Size = new System.Drawing.Size(75, 15);
            this.lblTimKiem.TabIndex = 5;
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Text = "🔍 Tìm kiếm:";
            // txtTimKiem
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Location = new System.Drawing.Point(115, 229);
            this.txtTimKiem.Size = new System.Drawing.Size(300, 23);
            this.txtTimKiem.TabIndex = 6;
            this.txtTimKiem.PlaceholderText = "Nhập Mã SV, Họ tên hoặc Khoa...";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // dgvSinhVien
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.Location = new System.Drawing.Point(20, 262);
            this.dgvSinhVien.Size = new System.Drawing.Size(740, 300);
            this.dgvSinhVien.TabIndex = 7;
            this.dgvSinhVien.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AllowUserToResizeRows = false;
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.MultiSelect = false;
            this.dgvSinhVien.RowHeadersVisible = false;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhVien.EnableHeadersVisualStyles = false;
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvSinhVien.ColumnHeadersHeight = 30;
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSinhVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellClick);
            this.dgvSinhVien.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgvSinhVien_KeyUp);
            // lblTongSo
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Location = new System.Drawing.Point(20, 572);
            this.lblTongSo.Size = new System.Drawing.Size(300, 18);
            this.lblTongSo.TabIndex = 8;
            this.lblTongSo.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTongSo.Text = "Tổng số sinh viên: 0";
            // lblThongKe
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Location = new System.Drawing.Point(20, 595);
            this.lblThongKe.Size = new System.Drawing.Size(740, 36);
            this.lblThongKe.TabIndex = 9;
            this.lblThongKe.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblThongKe.Text = "Theo khoa:";
            this.colMaSV.Name = "colMaSV";
            this.colMaSV.HeaderText = "Mã SV";
            this.colMaSV.DataPropertyName = "MaSV";
            this.colMaSV.FillWeight = 70F;
            this.colMaSV.ReadOnly = true;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.HeaderText = "Họ và Tên";
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 150F;
            this.colHoTen.ReadOnly = true;
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.DataPropertyName = "NgaySinh";
            this.colNgaySinh.FillWeight = 90F;
            this.colNgaySinh.ReadOnly = true;
            this.colNgaySinh.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colGioiTinh.Name = "colGioiTinh";
            this.colGioiTinh.HeaderText = "Giới tính";
            this.colGioiTinh.DataPropertyName = "GioiTinh";
            this.colGioiTinh.FillWeight = 65F;
            this.colGioiTinh.ReadOnly = true;
            this.colKhoa.Name = "colKhoa";
            this.colKhoa.HeaderText = "Khoa";
            this.colKhoa.DataPropertyName = "Khoa";
            this.colKhoa.FillWeight = 140F;
            this.colKhoa.ReadOnly = true;
            this.colDiemTB.Name = "colDiemTB";
            this.colDiemTB.HeaderText = "Điểm TB";
            this.colDiemTB.DataPropertyName = "DiemTB";
            this.colDiemTB.FillWeight = 70F;
            this.colDiemTB.ReadOnly = true;
            this.colDiemTB.DefaultCellStyle.Format = "0.##";
            this.colDiemTB.DefaultCellStyle.NullValue = "Chưa có";
            this.dgvSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaSV, this.colHoTen, this.colNgaySinh, this.colGioiTinh, this.colKhoa, this.colDiemTB });
            this.grpThongTin.Controls.Add(this.lblMaSV);
            this.grpThongTin.Controls.Add(this.txtMaSV);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblNgaySinh);
            this.grpThongTin.Controls.Add(this.dtpNgaySinh);
            this.grpThongTin.Controls.Add(this.lblGioiTinh);
            this.grpThongTin.Controls.Add(this.rdoNam);
            this.grpThongTin.Controls.Add(this.rdoNu);
            this.grpThongTin.Controls.Add(this.lblDiemTB);
            this.grpThongTin.Controls.Add(this.txtDiemTB);
            this.grpThongTin.Controls.Add(this.lblKhoa);
            this.grpThongTin.Controls.Add(this.cboKhoa);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.lblTongSo);
            this.Controls.Add(this.lblThongKe);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(796, 560);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Sinh Viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTB;
    }
}
