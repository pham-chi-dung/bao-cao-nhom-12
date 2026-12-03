using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySanBong
{
    public class frmBookingBilling : Form
    {
        private SplitContainer splitMain;
        private FlowLayoutPanel flpPitchMap;

        // Khu vực Đặt sân
        private ComboBox cboChonSan, cboGioBD, cboGioKT;
        private TextBox txtTenKhach, txtSDT;
        private DateTimePicker dtpNgayDat;
        private Label lblTamTinh;
        private Button btnDatSan;

        // Danh sách lịch đặt & Gọi dịch vụ / Thanh toán
        private DataGridView dgvBookings;
        private ComboBox cboDichVu;
        private NumericUpDown numSoLuongDV;
        private Button btnThemDV, btnCheckIn, btnThanhToan, btnHuyLich;
        private Label lblChiTietTien;

        private ErrorProvider _err = new ErrorProvider();

        public frmBookingBilling()
        {
            BuildUI();
            SetupBookingGrid();
            PopulateTimeCombos();
            BindCombos();
            WireEvents();

            this.Load += (s, e) =>
            {
                splitMain.SplitterDistance = 370;
                RenderPitchCards();
                UpdatePreviewFee();
            };
        }

        private void BuildUI()
        {
            this.Text = "Sơ Đồ Trạng Thái Sân, Đặt Lịch & Thanh Toán Hóa Đơn";
            this.ClientSize = new Size(1120, 650);
            this.Font = new Font("Segoe UI", 9.5F);
            _err.ContainerControl = this;
            _err.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                Width = 1120,
                SplitterWidth = 6
            };
            this.Controls.Add(splitMain);

            // ================= PANEL TRÁI: SƠ ĐỒ TRẠNG THÁI SÂN =================
            GroupBox grpMap = new GroupBox
            {
                Text = "Sơ đồ trạng thái sân hôm nay (Xanh: Trống | Vàng: Đã đặt | Đỏ: Đang đá)",
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            flpPitchMap = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            grpMap.Controls.Add(flpPitchMap);
            splitMain.Panel1.Controls.Add(grpMap);

            // ================= PANEL PHẢI: ĐẶT LỊCH & THANH TOÁN =================
            GroupBox grpBooking = new GroupBox
            {
                Text = "Đặt lịch sân mới (Tự động kiểm tra trùng giờ & tính giá Giờ Vàng 17h - 21h)",
                Dock = DockStyle.Top,
                Height = 165,
                Padding = new Padding(10)
            };

            cboChonSan = new ComboBox { Location = new Point(105, 28), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            dtpNgayDat = new DateTimePicker { Location = new Point(105, 64), Width = 220, Format = DateTimePickerFormat.Short };
            cboGioBD = new ComboBox { Location = new Point(105, 100), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioKT = new ComboBox { Location = new Point(230, 100), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList };

            txtTenKhach = new TextBox { Location = new Point(455, 28), Width = 220 };
            txtSDT = new TextBox { Location = new Point(455, 64), Width = 220 };

            lblTamTinh = new Label
            {
                Location = new Point(365, 103),
                Size = new Size(310, 22),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Text = "Tiền sân dự kiến: 0 VNĐ"
            };

            btnDatSan = new Button
            {
                Text = "Đặt sân ngay",
                Location = new Point(455, 128),
                Size = new Size(220, 30),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            grpBooking.Controls.AddRange(new Control[]
            {
                new Label { Text = "Chọn sân:", Location = new Point(18, 31), AutoSize = true }, cboChonSan,
                new Label { Text = "Ngày đá:", Location = new Point(18, 67), AutoSize = true }, dtpNgayDat,
                new Label { Text = "Khung giờ:", Location = new Point(18, 103), AutoSize = true }, cboGioBD,
                new Label { Text = "đến", Location = new Point(203, 103), AutoSize = true }, cboGioKT,
                new Label { Text = "Đội / Khách:", Location = new Point(365, 31), AutoSize = true }, txtTenKhach,
                new Label { Text = "Số ĐT:", Location = new Point(365, 67), AutoSize = true }, txtSDT,
                lblTamTinh, btnDatSan
            });

            // Thanh gọi thêm dịch vụ & chốt hóa đơn
            GroupBox grpBilling = new GroupBox
            {
                Text = "Gọi thêm dịch vụ & Thanh toán phiếu đang chọn",
                Dock = DockStyle.Bottom,
                Height = 115,
                Padding = new Padding(10)
            };

            cboDichVu = new ComboBox { Location = new Point(95, 28), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            numSoLuongDV = new NumericUpDown { Location = new Point(345, 28), Width = 65, Minimum = 1, Maximum = 100, Value = 1 };
            btnThemDV = new Button
            {
                Text = "+ Thêm dịch vụ",
                Location = new Point(420, 26),
                Size = new Size(130, 30),
                BackColor = Color.FromArgb(14, 116, 144),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            lblChiTietTien = new Label
            {
                Location = new Point(18, 72),
                Size = new Size(340, 24),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Firebrick,
                Text = "Chọn một phiếu đặt sân ở bảng trên..."
            };

            btnCheckIn = new Button
            {
                Text = "Nhận sân",
                Location = new Point(370, 68),
                Size = new Size(100, 34),
                BackColor = Color.FromArgb(217, 119, 6),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnThanhToan = new Button
            {
                Text = "Thanh toán && Xuất HĐ",
                Location = new Point(478, 68),
                Size = new Size(165, 34),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnHuyLich = new Button
            {
                Text = "Hủy lịch",
                Location = new Point(650, 68),
                Size = new Size(80, 34),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            grpBilling.Controls.AddRange(new Control[]
            {
                new Label { Text = "Dịch vụ:", Location = new Point(18, 31), AutoSize = true },
                cboDichVu, numSoLuongDV, btnThemDV,
                lblChiTietTien, btnCheckIn, btnThanhToan, btnHuyLich
            });

            dgvBookings = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White };

            splitMain.Panel2.Controls.Add(dgvBookings);
            splitMain.Panel2.Controls.Add(grpBilling);
            splitMain.Panel2.Controls.Add(grpBooking);
        }

        private void SetupBookingGrid()
        {
            dgvBookings.AutoGenerateColumns = false;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.MultiSelect = false;
            dgvBookings.ReadOnly = true;
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.RowHeadersVisible = false;

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã Phiếu", DataPropertyName = "MaDatSan", FillWeight = 11 });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sân Bóng", DataPropertyName = "TenSan", FillWeight = 20 });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Khách / Đội", DataPropertyName = "TenKhach", FillWeight = 18 });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ngày",
                DataPropertyName = "NgayDat",
                FillWeight = 11,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM" }
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giờ Đá", DataPropertyName = "KhungGio", FillWeight = 13 });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tổng Tiền",
                DataPropertyName = "TongTien",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng Thái", DataPropertyName = "TrangThai", FillWeight = 12 });

            dgvBookings.DataSource = FootballBUS.Bookings;
        }

        private void PopulateTimeCombos()
        {
            for (int h = 6; h <= 22; h++)
            {
                cboGioBD.Items.Add(new TimeSpan(h, 0, 0).ToString(@"hh\:mm"));
                cboGioBD.Items.Add(new TimeSpan(h, 30, 0).ToString(@"hh\:mm"));
                cboGioKT.Items.Add(new TimeSpan(h, 0, 0).ToString(@"hh\:mm"));
                cboGioKT.Items.Add(new TimeSpan(h, 30, 0).ToString(@"hh\:mm"));
            }
            cboGioKT.Items.Add("23:00");
            cboGioBD.SelectedItem = "17:00";
            cboGioKT.SelectedItem = "18:30";
        }

        private void BindCombos()
        {
            cboChonSan.DataSource = FootballBUS.Pitches;
            cboChonSan.DisplayMember = "TenSan";
            cboChonSan.ValueMember = "MaSan";

            cboDichVu.DataSource = FootballBUS.Services;
            cboDichVu.DisplayMember = "TenDV";
            cboDichVu.ValueMember = "MaDV";
        }

        private void WireEvents()
        {
            FootballBUS.DataChanged += () =>
            {
                if (!this.IsDisposed) RenderPitchCards();
            };

            cboChonSan.SelectedIndexChanged += (s, e) => UpdatePreviewFee();
            cboGioBD.SelectedIndexChanged += (s, e) => UpdatePreviewFee();
            cboGioKT.SelectedIndexChanged += (s, e) => UpdatePreviewFee();

            btnDatSan.Click += btnDatSan_Click;
            dgvBookings.SelectionChanged += (s, e) => UpdateSelectedBookingInfo();
            btnThemDV.Click += btnThemDV_Click;
            btnCheckIn.Click += btnCheckIn_Click;
            btnThanhToan.Click += btnThanhToan_Click;
            btnHuyLich.Click += btnHuyLich_Click;
        }

        private void UpdatePreviewFee()
        {
            Pitch p = cboChonSan.SelectedItem as Pitch;
            if (p == null || cboGioBD.SelectedItem == null || cboGioKT.SelectedItem == null) return;

            TimeSpan bd = TimeSpan.Parse(cboGioBD.SelectedItem.ToString());
            TimeSpan kt = TimeSpan.Parse(cboGioKT.SelectedItem.ToString());

            if (kt <= bd)
            {
                lblTamTinh.Text = "Giờ kết thúc phải lớn hơn giờ bắt đầu!";
                lblTamTinh.ForeColor = Color.Red;
                return;
            }

            decimal fee = FootballBUS.CalculatePitchFee(p, bd, kt);
            lblTamTinh.Text = string.Format("Tiền sân dự kiến: {0:#,##0} VNĐ", fee);
            lblTamTinh.ForeColor = Color.DarkGreen;
        }

        private void btnDatSan_Click(object sender, EventArgs e)
        {
            _err.Clear();
            Pitch p = cboChonSan.SelectedItem as Pitch;
            if (p == null) return;

            if (p.TrangThai == "Bảo trì")
            {
                MessageBox.Show("Sân này đang bảo trì, vui lòng chọn sân khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtTenKhach.Text)) { _err.SetError(txtTenKhach, "Nhập tên đội/khách!"); valid = false; }
            if (string.IsNullOrWhiteSpace(txtSDT.Text)) { _err.SetError(txtSDT, "Nhập SĐT liên hệ!"); valid = false; }
            if (!valid) return;

            TimeSpan bd = TimeSpan.Parse(cboGioBD.SelectedItem.ToString());
            TimeSpan kt = TimeSpan.Parse(cboGioKT.SelectedItem.ToString());
            if (kt <= bd)
            {
                MessageBox.Show("Khung giờ đặt không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra trùng lịch
            Booking conflict;
            if (FootballBUS.IsBookingConflict(p.MaSan, dtpNgayDat.Value, bd, kt, out conflict))
            {
                MessageBox.Show(string.Format("TRÙNG LỊCH! {0} đã được đội '{1}' đặt khung {2}.",
                    p.TenSan, conflict.TenKhach, conflict.KhungGio), "Cảnh báo trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Booking newBooking = new Booking
            {
                MaDatSan = FootballBUS.NextBookingId(),
                MaSan = p.MaSan,
                TenSan = p.TenSan,
                TenKhach = txtTenKhach.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                NgayDat = dtpNgayDat.Value.Date,
                GioBatDau = bd,
                GioKetThuc = kt,
                TienSan = FootballBUS.CalculatePitchFee(p, bd, kt),
                TrangThai = "Đã đặt"
            };

            FootballBUS.Bookings.Insert(0, newBooking);
            RenderPitchCards();
            txtTenKhach.Clear();
            txtSDT.Clear();

            frmMain parent = this.MdiParent as frmMain;
            if (parent != null)
                parent.SetAlert(string.Format("Đã tạo phiếu đặt sân {0} cho {1} ({2})", newBooking.MaDatSan, newBooking.TenKhach, newBooking.KhungGio));
        }

        private Booking GetSelectedBooking()
        {
            return dgvBookings.CurrentRow != null ? dgvBookings.CurrentRow.DataBoundItem as Booking : null;
        }

        private void UpdateSelectedBookingInfo()
        {
            Booking b = GetSelectedBooking();
            if (b == null)
            {
                lblChiTietTien.Text = "Chưa chọn phiếu đặt sân.";
                return;
            }

            lblChiTietTien.Text = string.Format("[{0}] Sân: {1:#,##0}đ + DV: {2:#,##0}đ = {3:#,##0} VNĐ",
                b.MaDatSan, b.TienSan, b.TienDichVu, b.TongTien);
        }

        private void btnThemDV_Click(object sender, EventArgs e)
        {
            Booking b = GetSelectedBooking();
            ServiceItem svc = cboDichVu.SelectedItem as ServiceItem;
            if (b == null || svc == null) return;

            if (b.TrangThai == "Đã thanh toán" || b.TrangThai == "Đã hủy")
            {
                MessageBox.Show("Chỉ thêm dịch vụ cho phiếu Đã đặt hoặc Đang đá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)numSoLuongDV.Value;
            if (qty > svc.SoLuongTon)
            {
                MessageBox.Show("Kho không đủ số lượng dịch vụ này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            svc.SoLuongTon -= qty;
            BookingServiceLine line = b.DichVuDaGoi.FirstOrDefault(x => x.MaDV == svc.MaDV);
            if (line != null) line.SoLuong += qty;
            else b.DichVuDaGoi.Add(new BookingServiceLine { MaDV = svc.MaDV, TenDV = svc.TenDV, SoLuong = qty, DonGia = svc.DonGia });

            b.NotifyTotalsChanged();
            UpdateSelectedBookingInfo();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            Booking b = GetSelectedBooking();
            if (b == null || b.TrangThai != "Đã đặt") return;

            b.TrangThai = "Đang đá";
            RenderPitchCards();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            Booking b = GetSelectedBooking();
            if (b == null) return;
            if (b.TrangThai == "Đã thanh toán" || b.TrangThai == "Đã hủy") return;

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận thanh toán phiếu {0}?\nTổng tiền: {1:#,##0} VNĐ\n\nBấm Yes để thanh toán và xuất hóa đơn CSV.", b.MaDatSan, b.TongTien),
                "Thanh toán hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                b.TrangThai = "Đã thanh toán";
                RenderPitchCards();
                UpdateSelectedBookingInfo();

                using (SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "CSV Invoice (*.csv)|*.csv",
                    FileName = string.Format("HoaDon_{0}_{1:yyyyMMdd}.csv", b.MaDatSan, DateTime.Now)
                })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        FootballBUS.ExportInvoiceCsv(b, sfd.FileName);
                        MessageBox.Show("Đã xuất hóa đơn CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnHuyLich_Click(object sender, EventArgs e)
        {
            Booking b = GetSelectedBooking();
            if (b == null || b.TrangThai == "Đã thanh toán") return;

            if (MessageBox.Show("Hủy lịch đặt sân " + b.MaDatSan + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                b.TrangThai = "Đã hủy";
                RenderPitchCards();
            }
        }

        // Vẽ thẻ trạng thái từng sân bóng trực quan bên trái
        private void RenderPitchCards()
        {
            flpPitchMap.SuspendLayout();
            flpPitchMap.Controls.Clear();

            foreach (Pitch p in FootballBUS.Pitches)
            {
                Booking activeBooking = FootballBUS.Bookings.FirstOrDefault(b =>
                    b.MaSan == p.MaSan && b.NgayDat.Date == DateTime.Today && b.TrangThai == "Đang đá");

                Booking upcomingBooking = FootballBUS.Bookings.FirstOrDefault(b =>
                    b.MaSan == p.MaSan && b.NgayDat.Date == DateTime.Today && b.TrangThai == "Đã đặt");

                Color cardColor = Color.FromArgb(22, 163, 74); // Xanh: Trống
                string statusText = "TRỐNG SÂN";
                string detailText = string.Format("Thường: {0:#,##0}đ | Vàng: {1:#,##0}đ", p.GiaGioThuong, p.GiaGioVang);

                if (p.TrangThai == "Bảo trì")
                {
                    cardColor = Color.FromArgb(100, 116, 139);
                    statusText = "ĐANG BẢO TRÌ";
                    detailText = "Tạm ngưng nhận lịch";
                }
                else if (activeBooking != null)
                {
                    cardColor = Color.FromArgb(220, 38, 38); // Đỏ: Đang đá
                    statusText = "ĐANG ĐÁ (" + activeBooking.KhungGio + ")";
                    detailText = "Đội: " + activeBooking.TenKhach;
                }
                else if (upcomingBooking != null)
                {
                    cardColor = Color.FromArgb(217, 119, 6); // Vàng: Đã có lịch
                    statusText = "CÓ LỊCH (" + upcomingBooking.KhungGio + ")";
                    detailText = "Đội: " + upcomingBooking.TenKhach;
                }

                Panel card = new Panel
                {
                    Size = new Size(325, 92),
                    Margin = new Padding(6),
                    BackColor = cardColor,
                    Cursor = Cursors.Hand
                };

                Label lblTitle = new Label
                {
                    Text = p.TenSan + " [" + p.LoaiSan + "]",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(10, 8),
                    AutoSize = true
                };

                Label lblStatus = new Label
                {
                    Text = "● " + statusText,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.LightYellow,
                    Location = new Point(10, 35),
                    AutoSize = true
                };

                Label lblDetail = new Label
                {
                    Text = detailText,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.White,
                    Location = new Point(10, 62),
                    AutoSize = true
                };

                card.Controls.AddRange(new Control[] { lblTitle, lblStatus, lblDetail });
                Pitch captured = p;
                EventHandler clickCard = (s, e) => { cboChonSan.SelectedItem = captured; };
                card.Click += clickCard;
                lblTitle.Click += clickCard;
                lblStatus.Click += clickCard;
                lblDetail.Click += clickCard;

                flpPitchMap.Controls.Add(card);
            }

            flpPitchMap.ResumeLayout();
        }
    }
}