using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySanBong
{
    public class frmPitchManager : Form
    {
        private TabControl tabControl1;
        private TabPage tabPitch, tabService;

        // Tab 1: Sân bóng
        private TextBox txtMaSan, txtTenSan, txtGiaThuong, txtGiaVang, txtHinhAnh;
        private ComboBox cboLoaiSan, cboTrangThaiSan;
        private PictureBox picSan;
        private Button btnChonAnh, btnAddSan, btnUpdateSan, btnDeleteSan, btnClearSan;
        private DataGridView dgvSan;

        // Tab 2: Dịch vụ
        private TextBox txtMaDV, txtTenDV, txtDonViTinh, txtDonGiaDV;
        private NumericUpDown numTonKho;
        private Button btnAddDV, btnUpdateDV, btnDeleteDV, btnClearDV;
        private DataGridView dgvDV;

        private BindingSource _bsPitch = new BindingSource();
        private BindingSource _bsService = new BindingSource();
        private ErrorProvider _err = new ErrorProvider();

        public frmPitchManager()
        {
            BuildUI();
            SetupGrids();
            SetupBindings();
            WireEvents();
            this.Load += (s, e) => { ClearPitchForm(); ClearServiceForm(); };
        }

        private void BuildUI()
        {
            this.Text = "Danh Mục Sân Bóng & Kho Dịch Vụ";
            this.ClientSize = new Size(1020, 620);
            this.Font = new Font("Segoe UI", 9.5F);
            _err.ContainerControl = this;
            _err.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            tabControl1 = new TabControl { Dock = DockStyle.Fill };
            tabPitch = new TabPage("1. Quản lý Danh mục Sân bóng");
            tabService = new TabPage("2. Quản lý Dịch vụ & Đồ uống");
            tabControl1.TabPages.AddRange(new TabPage[] { tabPitch, tabService });
            this.Controls.Add(tabControl1);

            // ================= TAB 1: SÂN BÓNG =================
            GroupBox grpPitch = new GroupBox
            {
                Text = "Thông tin sân bóng",
                Dock = DockStyle.Top,
                Height = 185,
                Padding = new Padding(10)
            };

            txtMaSan = new TextBox { Location = new Point(120, 28), Width = 200, ReadOnly = true, BackColor = Color.WhiteSmoke };
            txtTenSan = new TextBox { Location = new Point(120, 64), Width = 200 };
            cboLoaiSan = new ComboBox { Location = new Point(120, 100), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiSan.Items.AddRange(new object[] { "Sân 5 người", "Sân 7 người", "Sân 11 người" });

            txtGiaThuong = new TextBox { Location = new Point(485, 28), Width = 180 };
            txtGiaVang = new TextBox { Location = new Point(485, 64), Width = 180 };
            cboTrangThaiSan = new ComboBox { Location = new Point(485, 100), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThaiSan.Items.AddRange(new object[] { "Hoạt động", "Bảo trì" });

            txtHinhAnh = new TextBox { Location = new Point(120, 138), Width = 545, ReadOnly = true, BackColor = Color.WhiteSmoke };

            picSan = new PictureBox
            {
                Location = new Point(730, 20),
                Size = new Size(210, 112),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };
            btnChonAnh = new Button
            {
                Text = "Chọn ảnh sân...",
                Location = new Point(730, 137),
                Size = new Size(210, 30),
                BackColor = Color.FromArgb(14, 116, 144),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            grpPitch.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã sân:", Location = new Point(20, 31), AutoSize = true }, txtMaSan,
                new Label { Text = "Tên sân:", Location = new Point(20, 67), AutoSize = true }, txtTenSan,
                new Label { Text = "Loại sân:", Location = new Point(20, 103), AutoSize = true }, cboLoaiSan,
                new Label { Text = "Giá giờ thường:", Location = new Point(365, 31), AutoSize = true }, txtGiaThuong,
                new Label { Text = "Giá giờ vàng:", Location = new Point(365, 67), AutoSize = true }, txtGiaVang,
                new Label { Text = "Trạng thái:", Location = new Point(365, 103), AutoSize = true }, cboTrangThaiSan,
                new Label { Text = "Đường dẫn ảnh:", Location = new Point(20, 141), AutoSize = true }, txtHinhAnh,
                picSan, btnChonAnh
            });

            Panel pnlPitchBtns = new Panel { Dock = DockStyle.Top, Height = 46 };
            btnAddSan = MakeBtn("Thêm sân", new Point(12, 6), Color.FromArgb(22, 163, 74));
            btnUpdateSan = MakeBtn("Cập nhật", new Point(135, 6), Color.FromArgb(37, 99, 235));
            btnDeleteSan = MakeBtn("Xóa sân", new Point(258, 6), Color.FromArgb(220, 38, 38));
            btnClearSan = MakeBtn("Làm mới", new Point(381, 6), Color.FromArgb(100, 116, 139));
            pnlPitchBtns.Controls.AddRange(new Control[] { btnAddSan, btnUpdateSan, btnDeleteSan, btnClearSan });

            dgvSan = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White };
            tabPitch.Controls.Add(dgvSan);
            tabPitch.Controls.Add(pnlPitchBtns);
            tabPitch.Controls.Add(grpPitch);

            // ================= TAB 2: DỊCH VỤ =================
            GroupBox grpSvc = new GroupBox
            {
                Text = "Thông tin dịch vụ & đồ uống",
                Dock = DockStyle.Top,
                Height = 135,
                Padding = new Padding(10)
            };

            txtMaDV = new TextBox { Location = new Point(120, 30), Width = 180, ReadOnly = true, BackColor = Color.WhiteSmoke };
            txtTenDV = new TextBox { Location = new Point(120, 72), Width = 280 };
            txtDonViTinh = new TextBox { Location = new Point(520, 30), Width = 150 };
            txtDonGiaDV = new TextBox { Location = new Point(520, 72), Width = 150 };
            numTonKho = new NumericUpDown { Location = new Point(790, 30), Width = 130, Maximum = 10000 };

            grpSvc.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã dịch vụ:", Location = new Point(20, 33), AutoSize = true }, txtMaDV,
                new Label { Text = "Tên dịch vụ:", Location = new Point(20, 75), AutoSize = true }, txtTenDV,
                new Label { Text = "Đơn vị tính:", Location = new Point(430, 33), AutoSize = true }, txtDonViTinh,
                new Label { Text = "Đơn giá:", Location = new Point(430, 75), AutoSize = true }, txtDonGiaDV,
                new Label { Text = "Tồn kho:", Location = new Point(710, 33), AutoSize = true }, numTonKho
            });

            Panel pnlSvcBtns = new Panel { Dock = DockStyle.Top, Height = 46 };
            btnAddDV = MakeBtn("Thêm dịch vụ", new Point(12, 6), Color.FromArgb(22, 163, 74));
            btnUpdateDV = MakeBtn("Cập nhật", new Point(135, 6), Color.FromArgb(37, 99, 235));
            btnDeleteDV = MakeBtn("Xóa dịch vụ", new Point(258, 6), Color.FromArgb(220, 38, 38));
            btnClearDV = MakeBtn("Làm mới", new Point(381, 6), Color.FromArgb(100, 116, 139));
            pnlSvcBtns.Controls.AddRange(new Control[] { btnAddDV, btnUpdateDV, btnDeleteDV, btnClearDV });

            dgvDV = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White };
            tabService.Controls.Add(dgvDV);
            tabService.Controls.Add(pnlSvcBtns);
            tabService.Controls.Add(grpSvc);
        }

        private Button MakeBtn(string text, Point loc, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(115, 34),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void SetupGrids()
        {
            // Grid Sân bóng
            ConfigGridBase(dgvSan);
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã Sân", DataPropertyName = "MaSan", FillWeight = 12 });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Sân", DataPropertyName = "TenSan", FillWeight = 26 });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Sân", DataPropertyName = "LoaiSan", FillWeight = 15 });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Giá Giờ Thường",
                DataPropertyName = "GiaGioThuong",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Giá Giờ Vàng",
                DataPropertyName = "GiaGioVang",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng Thái", DataPropertyName = "TrangThai", FillWeight = 10 });
            dgvSan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "File Ảnh", DataPropertyName = "TenFileAnh", FillWeight = 12 });

            // Grid Dịch vụ
            ConfigGridBase(dgvDV);
            dgvDV.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã DV", DataPropertyName = "MaDV", FillWeight = 15 });
            dgvDV.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Dịch Vụ", DataPropertyName = "TenDV", FillWeight = 35 });
            dgvDV.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ĐVT", DataPropertyName = "DonViTinh", FillWeight = 15 });
            dgvDV.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn Giá",
                DataPropertyName = "DonGia",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDV.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tồn Kho",
                DataPropertyName = "SoLuongTon",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void ConfigGridBase(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
        }

        private void SetupBindings()
        {
            _bsPitch.DataSource = FootballBUS.Pitches;
            dgvSan.DataSource = _bsPitch;

            txtMaSan.DataBindings.Add("Text", _bsPitch, "MaSan", true, DataSourceUpdateMode.Never);
            txtTenSan.DataBindings.Add("Text", _bsPitch, "TenSan", true, DataSourceUpdateMode.Never);
            cboLoaiSan.DataBindings.Add("SelectedItem", _bsPitch, "LoaiSan", true, DataSourceUpdateMode.Never);
            txtGiaThuong.DataBindings.Add("Text", _bsPitch, "GiaGioThuong", true, DataSourceUpdateMode.Never, "", "0");
            txtGiaVang.DataBindings.Add("Text", _bsPitch, "GiaGioVang", true, DataSourceUpdateMode.Never, "", "0");
            cboTrangThaiSan.DataBindings.Add("SelectedItem", _bsPitch, "TrangThai", true, DataSourceUpdateMode.Never);
            txtHinhAnh.DataBindings.Add("Text", _bsPitch, "HinhAnh", true, DataSourceUpdateMode.Never);

            _bsService.DataSource = FootballBUS.Services;
            dgvDV.DataSource = _bsService;

            txtMaDV.DataBindings.Add("Text", _bsService, "MaDV", true, DataSourceUpdateMode.Never);
            txtTenDV.DataBindings.Add("Text", _bsService, "TenDV", true, DataSourceUpdateMode.Never);
            txtDonViTinh.DataBindings.Add("Text", _bsService, "DonViTinh", true, DataSourceUpdateMode.Never);
            txtDonGiaDV.DataBindings.Add("Text", _bsService, "DonGia", true, DataSourceUpdateMode.Never, "", "0");
            numTonKho.DataBindings.Add("Value", _bsService, "SoLuongTon", true, DataSourceUpdateMode.Never);
        }

        private void WireEvents()
        {
            // Sân bóng
            dgvSan.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && _bsPitch.Current is Pitch p)
                {
                    _err.Clear();
                    foreach (Control c in new Control[] { txtMaSan, txtTenSan, cboLoaiSan, txtGiaThuong, txtGiaVang, cboTrangThaiSan, txtHinhAnh })
                        foreach (Binding b in c.DataBindings) b.ReadValue();
                    LoadImageSafe(p.HinhAnh);
                }
            };

            btnChonAnh.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Ảnh sân (*.jpg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        txtHinhAnh.Text = ofd.FileName;
                        LoadImageSafe(ofd.FileName);
                    }
                }
            };

            btnAddSan.Click += (s, e) =>
            {
                decimal gt, gv;
                if (!ValidatePitch(out gt, out gv)) return;

                string id = FootballBUS.Pitches.Any(x => x.MaSan == txtMaSan.Text) ? FootballBUS.NextPitchId() : txtMaSan.Text;
                FootballBUS.Pitches.Add(new Pitch
                {
                    MaSan = id,
                    TenSan = txtTenSan.Text.Trim(),
                    LoaiSan = cboLoaiSan.SelectedItem.ToString(),
                    GiaGioThuong = gt,
                    GiaGioVang = gv,
                    TrangThai = cboTrangThaiSan.SelectedItem.ToString(),
                    HinhAnh = txtHinhAnh.Text.Trim()
                });
                FootballBUS.RaiseDataChanged();
                ClearPitchForm();
            };

            btnUpdateSan.Click += (s, e) =>
            {
                Pitch target = FootballBUS.Pitches.FirstOrDefault(x => x.MaSan == txtMaSan.Text);
                if (target == null) return;
                decimal gt, gv;
                if (!ValidatePitch(out gt, out gv)) return;

                target.TenSan = txtTenSan.Text.Trim();
                target.LoaiSan = cboLoaiSan.SelectedItem.ToString();
                target.GiaGioThuong = gt;
                target.GiaGioVang = gv;
                target.TrangThai = cboTrangThaiSan.SelectedItem.ToString();
                target.HinhAnh = txtHinhAnh.Text.Trim();
                FootballBUS.RaiseDataChanged();
                MessageBox.Show("Đã cập nhật thông tin sân bóng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnDeleteSan.Click += (s, e) =>
            {
                Pitch target = FootballBUS.Pitches.FirstOrDefault(x => x.MaSan == txtMaSan.Text);
                if (target == null) return;
                if (MessageBox.Show("Xóa sân '" + target.TenSan + "'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    FootballBUS.Pitches.Remove(target);
                    FootballBUS.RaiseDataChanged();
                    ClearPitchForm();
                }
            };

            btnClearSan.Click += (s, e) => ClearPitchForm();

            // Dịch vụ
            dgvDV.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    _err.Clear();
                    foreach (Control c in new Control[] { txtMaDV, txtTenDV, txtDonViTinh, txtDonGiaDV, numTonKho })
                        foreach (Binding b in c.DataBindings) b.ReadValue();
                }
            };

            btnAddDV.Click += (s, e) =>
            {
                decimal gia;
                if (!ValidateService(out gia)) return;
                string id = FootballBUS.Services.Any(x => x.MaDV == txtMaDV.Text) ? FootballBUS.NextServiceId() : txtMaDV.Text;
                FootballBUS.Services.Add(new ServiceItem
                {
                    MaDV = id,
                    TenDV = txtTenDV.Text.Trim(),
                    DonViTinh = txtDonViTinh.Text.Trim(),
                    DonGia = gia,
                    SoLuongTon = (int)numTonKho.Value
                });
                ClearServiceForm();
            };

            btnUpdateDV.Click += (s, e) =>
            {
                ServiceItem target = FootballBUS.Services.FirstOrDefault(x => x.MaDV == txtMaDV.Text);
                if (target == null) return;
                decimal gia;
                if (!ValidateService(out gia)) return;

                target.TenDV = txtTenDV.Text.Trim();
                target.DonViTinh = txtDonViTinh.Text.Trim();
                target.DonGia = gia;
                target.SoLuongTon = (int)numTonKho.Value;
                MessageBox.Show("Đã cập nhật dịch vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnDeleteDV.Click += (s, e) =>
            {
                ServiceItem target = FootballBUS.Services.FirstOrDefault(x => x.MaDV == txtMaDV.Text);
                if (target == null) return;
                if (MessageBox.Show("Xóa dịch vụ '" + target.TenDV + "'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    FootballBUS.Services.Remove(target);
                    ClearServiceForm();
                }
            };

            btnClearDV.Click += (s, e) => ClearServiceForm();
        }

        private bool ValidatePitch(out decimal gt, out decimal gv)
        {
            _err.Clear();
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtTenSan.Text)) { _err.SetError(txtTenSan, "Nhập tên sân!"); ok = false; }
            if (cboLoaiSan.SelectedIndex < 0) { _err.SetError(cboLoaiSan, "Chọn loại sân!"); ok = false; }
            if (!decimal.TryParse(txtGiaThuong.Text, out gt) || gt < 0) { _err.SetError(txtGiaThuong, "Giá không hợp lệ!"); ok = false; }
            if (!decimal.TryParse(txtGiaVang.Text, out gv) || gv < 0) { _err.SetError(txtGiaVang, "Giá không hợp lệ!"); ok = false; }
            return ok;
        }

        private bool ValidateService(out decimal gia)
        {
            _err.Clear();
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtTenDV.Text)) { _err.SetError(txtTenDV, "Nhập tên dịch vụ!"); ok = false; }
            if (string.IsNullOrWhiteSpace(txtDonViTinh.Text)) { _err.SetError(txtDonViTinh, "Nhập ĐVT!"); ok = false; }
            if (!decimal.TryParse(txtDonGiaDV.Text, out gia) || gia < 0) { _err.SetError(txtDonGiaDV, "Đơn giá không hợp lệ!"); ok = false; }
            return ok;
        }

        private void ClearPitchForm()
        {
            _err.Clear();
            dgvSan.ClearSelection();
            txtMaSan.Text = FootballBUS.PeekNextPitchId();
            txtTenSan.Clear();
            cboLoaiSan.SelectedIndex = 0;
            txtGiaThuong.Text = "250000";
            txtGiaVang.Text = "400000";
            cboTrangThaiSan.SelectedIndex = 0;
            txtHinhAnh.Clear();
            LoadImageSafe(null);
        }

        private void ClearServiceForm()
        {
            _err.Clear();
            dgvDV.ClearSelection();
            txtMaDV.Text = FootballBUS.PeekNextServiceId();
            txtTenDV.Clear();
            txtDonViTinh.Text = "Chai";
            txtDonGiaDV.Text = "15000";
            numTonKho.Value = 50;
        }

        private void LoadImageSafe(string path)
        {
            if (picSan.Image != null) { Image old = picSan.Image; picSan.Image = null; old.Dispose(); }
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;
            try
            {
                using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(path)))
                using (Image img = Image.FromStream(ms))
                    picSan.Image = new Bitmap(img);
            }
            catch { }
        }
    }
}