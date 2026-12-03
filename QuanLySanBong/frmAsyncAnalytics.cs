using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySanBong
{
    public class frmAsyncAnalytics : Form
    {
        private Button btnLoadReport, btnCancelReport, btnToggleMonitor;
        private Label lblReportStatus, lblTotalRevenue, lblMonitorStatus;
        private DataGridView dgvRevenue, dgvMonitorLog;

        private CancellationTokenSource _reportCts;
        private CancellationTokenSource _monitorCts;
        private bool _isMonitoring = false;

        public frmAsyncAnalytics()
        {
            BuildUI();
            SetupGrids();

            btnLoadReport.Click += btnLoadReport_Click;
            btnCancelReport.Click += (s, e) => { if (_reportCts != null) _reportCts.Cancel(); };
            btnToggleMonitor.Click += (s, e) => { if (_isMonitoring) StopMonitor(); else StartMonitor(); };

            this.Load += (s, e) => StartMonitor();
            this.FormClosing += (s, e) =>
            {
                if (_reportCts != null) _reportCts.Cancel();
                StopMonitor();
                frmMain parent = this.MdiParent as frmMain;
                if (parent != null) parent.SetLoadingState(false, "Hệ thống sẵn sàng.");
            };
        }

        private void BuildUI()
        {
            this.Text = "Thống Kê Doanh Thu (Async/Await) & Giám Sát Lịch Sân Thời Gian Thực";
            this.ClientSize = new Size(1050, 620);
            this.Font = new Font("Segoe UI", 9.5F);

            // Phần 1: Báo cáo doanh thu bất đồng bộ
            GroupBox grpTop = new GroupBox
            {
                Text = "1. Báo Cáo Tổng Hợp Doanh Thu Sân & Dịch Vụ (Async / Await + Task.Run - Không đơ giao diện)",
                Dock = DockStyle.Top,
                Height = 290,
                Padding = new Padding(10)
            };

            btnLoadReport = new Button
            {
                Text = "Tải Báo Cáo Doanh Thu",
                Location = new Point(15, 28),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnCancelReport = new Button
            {
                Text = "Hủy tải",
                Location = new Point(225, 28),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            lblReportStatus = new Label
            {
                Text = "Bấm nút để tổng hợp doanh thu (giả lập truy vấn lớn 3.5 giây)...",
                Location = new Point(330, 37),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            lblTotalRevenue = new Label
            {
                Text = "Tổng doanh thu hệ thống: 0 VNĐ",
                Location = new Point(15, 72),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            dgvRevenue = new DataGridView
            {
                Location = new Point(15, 102),
                Size = new Size(1015, 172),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackgroundColor = Color.White
            };

            grpTop.Controls.AddRange(new Control[] { btnLoadReport, btnCancelReport, lblReportStatus, lblTotalRevenue, dgvRevenue });

            // Phần 2: Luồng chạy ngầm quét lịch sân + Safe Cross-Thread Invoke
            GroupBox grpBottom = new GroupBox
            {
                Text = "2. Tiến Trình Ngầm Quét Lịch Sân & Cảnh Báo Tự Động (Background Thread + this.Invoke - Mỗi 3 giây)",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            btnToggleMonitor = new Button
            {
                Text = "Tạm dừng quét ngầm",
                Location = new Point(15, 28),
                Size = new Size(180, 34),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            lblMonitorStatus = new Label
            {
                Text = "Đang chạy luồng quét lịch sân tự động...",
                Location = new Point(210, 36),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            dgvMonitorLog = new DataGridView
            {
                Location = new Point(15, 72),
                Size = new Size(1015, 235),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackgroundColor = Color.White
            };

            grpBottom.Controls.AddRange(new Control[] { btnToggleMonitor, lblMonitorStatus, dgvMonitorLog });

            this.Controls.Add(grpBottom);
            this.Controls.Add(grpTop);
        }

        private void SetupGrids()
        {
            dgvRevenue.AutoGenerateColumns = false;
            dgvRevenue.ReadOnly = true;
            dgvRevenue.AllowUserToAddRows = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.RowHeadersVisible = false;

            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Sân", DataPropertyName = "LoaiSan", FillWeight = 25 });
            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượt Đặt", DataPropertyName = "SoLuotDat", FillWeight = 15 });
            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Doanh Thu Tiền Sân",
                DataPropertyName = "DoanhThuSan",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Doanh Thu Dịch Vụ",
                DataPropertyName = "DoanhThuDichVu",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tổng Doanh Thu",
                DataPropertyName = "TongDoanhThu",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvMonitorLog.ReadOnly = true;
            dgvMonitorLog.AllowUserToAddRows = false;
            dgvMonitorLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonitorLog.RowHeadersVisible = false;
            dgvMonitorLog.Columns.Add("colTime", "Thời điểm quét");
            dgvMonitorLog.Columns.Add("colThread", "Worker Thread");
            dgvMonitorLog.Columns.Add("colActive", "Số sân đang đá");
            dgvMonitorLog.Columns.Add("colPending", "Số lịch chờ đá");
            dgvMonitorLog.Columns.Add("colNote", "Thông báo hệ thống");
        }

        // =============================================================
        // SCENARIO B: TẢI BÁO CÁO DOANH THU BẤT ĐỒNG BỘ (ASYNC / AWAIT)
        // =============================================================
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            btnCancelReport.Enabled = true;
            lblReportStatus.Text = "Đang truy xuất dữ liệu & tổng hợp doanh thu trên luồng phụ...";
            lblReportStatus.ForeColor = Color.DarkOrange;

            _reportCts = new CancellationTokenSource();
            CancellationToken token = _reportCts.Token;

            frmMain parent = this.MdiParent as frmMain;
            if (parent != null)
                parent.SetLoadingState(true, "Đang tải báo cáo doanh thu sân bóng...");

            try
            {
                List<Pitch> pitchSnap = FootballBUS.Pitches.ToList();
                List<Booking> bookingSnap = FootballBUS.Bookings.ToList();

                // Đẩy tác vụ nặng xuống Worker Thread bằng Task.Run + await
                List<RevenueStatItem> stats = await Task.Run(async () =>
                {
                    await Task.Delay(3500, token); // Giả lập tính toán nặng 3.5 giây

                    var result = pitchSnap
                        .GroupBy(p => p.LoaiSan)
                        .Select(g =>
                        {
                            var maSans = g.Select(x => x.MaSan).ToList();
                            var matchedBookings = bookingSnap
                                .Where(b => maSans.Contains(b.MaSan) && b.TrangThai != "Đã hủy")
                                .ToList();

                            return new RevenueStatItem
                            {
                                LoaiSan = g.Key,
                                SoLuotDat = matchedBookings.Count,
                                DoanhThuSan = matchedBookings.Sum(b => b.TienSan),
                                DoanhThuDichVu = matchedBookings.Sum(b => b.TienDichVu)
                            };
                        })
                        .ToList();

                    return result;
                }, token);

                dgvRevenue.DataSource = stats;
                lblTotalRevenue.Text = string.Format("Tổng doanh thu hệ thống: {0:#,##0} VNĐ", stats.Sum(x => x.TongDoanhThu));
                lblReportStatus.Text = string.Format("Hoàn tất tải báo cáo lúc {0:HH:mm:ss}.", DateTime.Now);
                lblReportStatus.ForeColor = Color.DarkGreen;

                if (parent != null)
                    parent.SetLoadingState(false, "Tải báo cáo doanh thu hoàn tất.");
            }
            catch (OperationCanceledException)
            {
                lblReportStatus.Text = "Đã hủy tác vụ tải báo cáo.";
                lblReportStatus.ForeColor = Color.Crimson;
                if (parent != null) parent.SetLoadingState(false, "Đã hủy tải báo cáo.");
            }
            finally
            {
                btnLoadReport.Enabled = true;
                btnCancelReport.Enabled = false;
                if (_reportCts != null) { _reportCts.Dispose(); _reportCts = null; }
            }
        }

        // =============================================================
        // SCENARIO C: QUÉT LỊCH NGẦM + CẬP NHẬT UI AN TOÀN (THIS.INVOKE)
        // =============================================================
        private void StartMonitor()
        {
            if (_isMonitoring) return;
            _isMonitoring = true;
            _monitorCts = new CancellationTokenSource();
            CancellationToken token = _monitorCts.Token;

            btnToggleMonitor.Text = "Tạm dừng quét ngầm";
            btnToggleMonitor.BackColor = Color.FromArgb(220, 38, 38);

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try { await Task.Delay(3000, token); }
                    catch (TaskCanceledException) { break; }

                    int threadId = Thread.CurrentThread.ManagedThreadId;
                    List<Booking> currentBookings = FootballBUS.Bookings.ToList();
                    int playingCount = currentBookings.Count(b => b.TrangThai == "Đang đá");
                    int bookedCount = currentBookings.Count(b => b.TrangThai == "Đã đặt");
                    string timeStr = DateTime.Now.ToString("HH:mm:ss");
                    string note = bookedCount > 0
                        ? string.Format("Có {0} lịch đặt đang chờ khách check-in.", bookedCount)
                        : "Tất cả lịch đặt đều ổn định.";

                    // Quy tắc Safe Cross-Thread: dùng this.Invoke() trước khi chạm vào Control
                    UpdateMonitorUI_ThreadSafe(timeStr, threadId, playingCount, bookedCount, note);
                }
            }, token);
        }

        private void StopMonitor()
        {
            if (!_isMonitoring) return;
            _isMonitoring = false;
            if (_monitorCts != null) { _monitorCts.Cancel(); _monitorCts.Dispose(); _monitorCts = null; }

            if (!this.IsDisposed)
            {
                btnToggleMonitor.Text = "Tiếp tục quét ngầm";
                btnToggleMonitor.BackColor = Color.FromArgb(22, 163, 74);
                lblMonitorStatus.Text = "Đã tạm dừng luồng quét lịch sân.";
            }
        }

        private void UpdateMonitorUI_ThreadSafe(string timeStr, int threadId, int playing, int booked, string note)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateMonitorUI_ThreadSafe(timeStr, threadId, playing, booked, note)));
                return;
            }

            lblMonitorStatus.Text = string.Format("Quét lúc {0} (Thread #{1}) — Đang đá: {2} sân | Chờ đá: {3} lịch",
                timeStr, threadId, playing, booked);

            dgvMonitorLog.Rows.Insert(0, timeStr, "BG #" + threadId, playing + " sân", booked + " lịch", note);
            if (dgvMonitorLog.Rows.Count > 40)
                dgvMonitorLog.Rows.RemoveAt(dgvMonitorLog.Rows.Count - 1);

            frmMain parent = this.MdiParent as frmMain;
            if (parent != null)
                parent.SetAlert(string.Format("[Giám sát {0}] Đang đá: {1} sân | Chờ nhận sân: {2} lịch", timeStr, playing, booked));
        }
    }
}