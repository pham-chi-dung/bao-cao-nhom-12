using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySanBong
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuSystem, mnuSwitchUser, mnuExit;
        private ToolStripMenuItem mnuManage, mnuBookingBilling, mnuPitchCatalog;
        private ToolStripMenuItem mnuReport, mnuAsyncAnalytics;
        private ToolStripMenuItem mnuWindow, mnuCascade, mnuTileH, mnuTileV;

        private ToolStrip toolStrip1;
        private ToolStripButton tsbBooking, tsbCatalog, tsbAnalytics, tsbExit;

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tsslUser;
        private ToolStripStatusLabel tsslAlert;
        private ToolStripStatusLabel tsslClock;
        private ToolStripProgressBar tspbMain;

        private System.Windows.Forms.Timer tmrClock;
        private string _currentUser = "Trần Minh Quản (Quản lý ca chiều)";

        public frmMain()
        {
            BuildUI();
            WireEvents();

            // Tự động mở màn hình Sơ đồ sân & Đặt lịch khi khởi động
            this.Load += (s, e) => OpenChildForm<frmBookingBilling>();
        }

        private void BuildUI()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ SÂN BÓNG ĐÁ MINI (MDI & ASYNC)";
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(1050, 680);

            // 1. MenuStrip
            menuStrip1 = new MenuStrip { Font = new Font("Segoe UI", 9.5F) };

            mnuSystem = new ToolStripMenuItem("Hệ thống");
            mnuSwitchUser = new ToolStripMenuItem("Đổi nhân viên trực ca");
            mnuExit = new ToolStripMenuItem("Thoát", null, null, Keys.Alt | Keys.F4);
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuSwitchUser, new ToolStripSeparator(), mnuExit });

            mnuManage = new ToolStripMenuItem("Quản lý Nghiệp vụ");
            mnuBookingBilling = new ToolStripMenuItem("Sơ đồ Sân, Đặt lịch && Thanh toán", null, null, Keys.Control | Keys.D1);
            mnuPitchCatalog = new ToolStripMenuItem("Danh mục Sân bóng && Dịch vụ", null, null, Keys.Control | Keys.D2);
            mnuManage.DropDownItems.AddRange(new ToolStripItem[] { mnuBookingBilling, mnuPitchCatalog });

            mnuReport = new ToolStripMenuItem("Báo cáo && Giám sát");
            mnuAsyncAnalytics = new ToolStripMenuItem("Thống kê Doanh thu (Async) && Quét lịch ngầm", null, null, Keys.Control | Keys.D3);
            mnuReport.DropDownItems.Add(mnuAsyncAnalytics);

            mnuWindow = new ToolStripMenuItem("Cửa sổ");
            mnuCascade = new ToolStripMenuItem("Sắp xếp chồng (Cascade)");
            mnuTileH = new ToolStripMenuItem("Chia ngang (Tile Horizontal)");
            mnuTileV = new ToolStripMenuItem("Chia dọc (Tile Vertical)");
            mnuWindow.DropDownItems.AddRange(new ToolStripItem[] { mnuCascade, mnuTileH, mnuTileV });
            menuStrip1.MdiWindowListItem = mnuWindow;

            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuManage, mnuReport, mnuWindow });

            // 2. ToolStrip (với icon vẽ tự động bằng code)
            toolStrip1 = new ToolStrip { ImageScalingSize = new Size(20, 20), Padding = new Padding(4, 2, 4, 2) };
            tsbBooking = new ToolStripButton("Sơ đồ & Đặt sân", CreateIcon(Color.FromArgb(22, 163, 74), "⚽")) { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            tsbCatalog = new ToolStripButton("Quản lý Sân & Dịch vụ", CreateIcon(Color.FromArgb(37, 99, 235), "⚙")) { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            tsbAnalytics = new ToolStripButton("Thống kê & Giám sát", CreateIcon(Color.FromArgb(217, 119, 6), "📊")) { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            tsbExit = new ToolStripButton("Thoát", CreateIcon(Color.FromArgb(220, 38, 38), "×")) { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };

            toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                tsbBooking, new ToolStripSeparator(),
                tsbCatalog, new ToolStripSeparator(),
                tsbAnalytics, new ToolStripSeparator(),
                tsbExit
            });

            // 3. StatusStrip
            statusStrip1 = new StatusStrip();
            tsslUser = new ToolStripStatusLabel("Nhân viên: " + _currentUser)
            {
                BorderSides = ToolStripStatusLabelBorderSides.Right,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            tsslAlert = new ToolStripStatusLabel("Hệ thống sẵn sàng phục vụ.")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            tspbMain = new ToolStripProgressBar
            {
                Size = new Size(180, 18),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            tsslClock = new ToolStripStatusLabel(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
            {
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };

            statusStrip1.Items.AddRange(new ToolStripItem[] { tsslUser, tsslAlert, tspbMain, tsslClock });

            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(statusStrip1);
            this.Controls.Add(toolStrip1);
            this.Controls.Add(menuStrip1);

            tmrClock = new System.Windows.Forms.Timer { Interval = 1000 };
            tmrClock.Start();
        }

        private void WireEvents()
        {
            tmrClock.Tick += (s, e) => tsslClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            mnuBookingBilling.Click += (s, e) => OpenChildForm<frmBookingBilling>();
            tsbBooking.Click += (s, e) => OpenChildForm<frmBookingBilling>();

            mnuPitchCatalog.Click += (s, e) => OpenChildForm<frmPitchManager>();
            tsbCatalog.Click += (s, e) => OpenChildForm<frmPitchManager>();

            mnuAsyncAnalytics.Click += (s, e) => OpenChildForm<frmAsyncAnalytics>();
            tsbAnalytics.Click += (s, e) => OpenChildForm<frmAsyncAnalytics>();

            mnuCascade.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);
            mnuTileH.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            mnuTileV.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);

            mnuSwitchUser.Click += (s, e) =>
            {
                _currentUser = _currentUser.Contains("chiều")
                    ? "Lê Hoàng Nam (Quản lý ca tối)"
                    : "Trần Minh Quản (Quản lý ca chiều)";
                tsslUser.Text = "Nhân viên: " + _currentUser;
                SetAlert("Đã chuyển giao ca làm việc sang: " + _currentUser);
            };

            mnuExit.Click += (s, e) => this.Close();
            tsbExit.Click += (s, e) => this.Close();

            this.FormClosing += (s, e) =>
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm Quản lý Sân bóng?", "Xác nhận thoát",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            };
        }

        // Mở Form con theo chuẩn Single Instance MDI
        public void OpenChildForm<T>() where T : Form, new()
        {
            Form existing = this.MdiChildren.FirstOrDefault(f => f is T);
            if (existing != null)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                return;
            }

            T child = new T
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            child.Show();
        }

        // API Thread-Safe cho các Form Con gọi cập nhật StatusStrip & ProgressBar
        public void SetLoadingState(bool isLoading, string message)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetLoadingState(isLoading, message)));
                return;
            }

            tspbMain.Visible = isLoading;
            tsslAlert.Text = message;
        }

        public void SetAlert(string message)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetAlert(message)));
                return;
            }

            tsslAlert.Text = message;
        }

        private Bitmap CreateIcon(Color bg, string text)
        {
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(bg))
                    g.FillEllipse(b, 1, 1, 18, 18);
                using (Font f = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(text, f, Brushes.White, new RectangleF(0, 0, 20, 20), sf);
            }
            return bmp;
        }
    }
}