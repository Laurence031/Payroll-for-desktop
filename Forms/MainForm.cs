using Guna.UI2.WinForms;
using System.Net;
using System.Text.Json;
using payrollfinals.Data;

namespace payrollfinals.Forms
{
    public partial class MainForm : Form
    {
        private readonly DashboardPage _dashboardPage = new DashboardPage();
        private readonly AttendancePage _attendancePage = new AttendancePage();
        private readonly PayrollPage _payrollPage = new PayrollPage();


        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;

            Load += MainForm_Load;
            btnDashboard.Click += (s, e) => ShowPage(_dashboardPage);
            btnEmployees.Click += (s, e) =>
            {
                ShowPage(_attendancePage);
                _attendancePage.RefreshData();
            };
            btnPayroll.Click += (s, e) =>
            {
                ShowPage(_payrollPage);
                _payrollPage.RefreshData();
            };

            CreateLogoutButton();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                PayrollApiClient.Shared.VerifyAdminAccess();
                ShowPage(_dashboardPage);
            }
            catch (Exception ex) when (ex is PayrollApiException
                or HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Payroll API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        // Nagpapalit ng pahina sa loob ng pnlContent
        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        // ---------- Log out ----------
        // Ginagawa sa code ang button, nasa ilalim ng sidebar
        private void CreateLogoutButton()
        {
            var btnLogout = new Guna2Button
            {
                Name = "btnLogout",
                Text = "Log out",
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Color.FromArgb(70, 130, 180),
                BorderRadius = 10,
                Size = new Size(200, 44),
                Location = new Point(20, guna2Panel1.Height - 70),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Cursor = Cursors.Hand
            };
            btnLogout.HoverState.FillColor = Color.FromArgb(180, 20, 26);
            btnLogout.Click += btnLogout_Click;

            guna2Panel1.Controls.Add(btnLogout);
            btnLogout.BringToFront();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to Log out?", "Log out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            Form1? login = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (login == null)
            {
                Application.Exit();
                return;
            }

            // Ibalik muna ang login bago isara ang MainForm
            login.ReturnToLogin();
            Close();
        }

        // Mga walang laman na method na baka naka-wire pa sa designer
        private void btnDashboard_Click(object? sender, EventArgs e) { }
        private void btnEmployees_Click(object? sender, EventArgs e) { }
        private void btnPayroll_Click(object? sender, EventArgs e) { }
        private void Guna2Panel1_Paint(object? sender, PaintEventArgs e) { }
        private void Guna2Panel4_Paint(object? sender, PaintEventArgs e) { }
        private void label1_Click_1(object? sender, EventArgs e) { }
    }
}