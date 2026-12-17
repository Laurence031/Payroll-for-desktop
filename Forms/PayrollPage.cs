using payrollfinals.Data;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Forms
{
    public partial class PayrollPage : UserControl
    {
        private readonly ApiEmployeeRepository _employees = new ApiEmployeeRepository();
        private readonly ApiAttendanceRepository _attendance = new ApiAttendanceRepository();
        private readonly PayrollCalculator _calculator = new PayrollCalculator();

        private List<PayrollResult> _results = new List<PayrollResult>();
        private Dictionary<string, Employee> _employeeById = new Dictionary<string, Employee>();
        private bool _loaded = false;

        public PayrollPage()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || _loaded) return;
            _loaded = true;

            SetupGrid();

            txtSearch.TextChanged += (s, ev) => ShowList();
            dtpMonth.ValueChanged += (s, ev) => RefreshData();
            dgvPayroll.SelectionChanged += (s, ev) => ShowDetails(GetSelected());
            // -= muna para isang beses lang tumakbo
            btnPayslip.Click -= btnPayslip_Click;
            btnPayslip.Click += btnPayslip_Click;


            RefreshData();
        }

        // ---------- Grid ----------
        private void SetupGrid()
        {
            dgvPayroll.Columns.Clear();
            dgvPayroll.Columns.Add("colName", "Employee");
            dgvPayroll.Columns.Add("colPosition", "Position");
            dgvPayroll.Columns.Add("colHourly", "Hourly Rate");
            dgvPayroll.Columns.Add("colDaily", "Daily Rate");
            dgvPayroll.Columns.Add("colOvertime", "Overtime Pay");
            dgvPayroll.Columns.Add("colAbsence", "Absence Deduction");
            dgvPayroll.Columns.Add("colNet", "Net Pay");

            dgvPayroll.Columns["colName"]!.FillWeight = 26;
            dgvPayroll.Columns["colPosition"]!.FillWeight = 18;
            dgvPayroll.Columns["colHourly"]!.FillWeight = 12;
            dgvPayroll.Columns["colDaily"]!.FillWeight = 12;
            dgvPayroll.Columns["colOvertime"]!.FillWeight = 14;
            dgvPayroll.Columns["colAbsence"]!.FillWeight = 16;
            dgvPayroll.Columns["colNet"]!.FillWeight = 16;

            foreach (string name in new[] { "colHourly", "colDaily", "colOvertime", "colAbsence", "colNet" })
                dgvPayroll.Columns[name]!.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

            dgvPayroll.Columns["colNet"]!.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        // Kinukuwenta ulit ang payroll ng lahat ng empleyado para sa napiling buwan
        public void RefreshData()
        {
            int year = dtpMonth.Value.Year;
            int month = dtpMonth.Value.Month;

            List<Employee> employees = _employees.GetAll();
            _employeeById = employees.ToDictionary(x => x.Id);

            List<AttendanceRecord> records = _attendance.GetAllByMonth(year, month);
            Dictionary<string, AttendanceSummary> summaries =
                AttendanceCalculator.SummarizeAll(employees, year, month, records);

            _results = employees
                .Select(emp => _calculator.Compute(
                    emp, AttendanceCalculator.ToPayrollInput(summaries[emp.Id])))
                .ToList();

            ShowList();
        }

        private void ShowList()
        {
            if (dgvPayroll.Columns.Count == 0) SetupGrid();

            string keyword = txtSearch.Text.Trim();

            IEnumerable<PayrollResult> list = _results;
            if (keyword.Length > 0)
                list = list.Where(x =>
                    x.EmployeeName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.Position.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            dgvPayroll.Rows.Clear();
            foreach (PayrollResult r in list)
            {
                int index = dgvPayroll.Rows.Add(
                    r.EmployeeName,
                    r.Position,
                    Peso(r.HourlyRate),
                    Peso(r.DailyRate),
                    Peso(r.OvertimePay),
                    Peso(r.AbsenceDeduction),
                    Peso(r.NetPay));
                dgvPayroll.Rows[index].Tag = r.EmployeeId;
            }

            ShowDetails(GetSelected());
        }

        private PayrollResult? GetSelected()
        {
            if (dgvPayroll.CurrentRow?.Tag is string id)
                return _results.FirstOrDefault(x => x.EmployeeId == id);
            return null;
        }

        // ---------- Panel sa kanan ----------
        private void ShowDetails(PayrollResult? r)
        {
            ClearBreakdown();

            if (r == null)
            {
                lblDetailName.Text = "Select an employee";
                lblDetailSub.Text = "Position";
                lblNetPayValue.Text = Peso(0m);
                SetPhoto(null);
                return;
            }

            lblDetailName.Text = r.EmployeeName;
            lblDetailSub.Text = r.Position;
            lblNetPayValue.Text = Peso(r.NetPay);

            _employeeById.TryGetValue(r.EmployeeId, out Employee? emp);
            SetPhoto(emp?.PhotoPath);

            pnlBreakdown.SuspendLayout();
            int y = 0;

            AddRow(ref y, "Daily rate", Peso(r.DailyRate));
            AddRow(ref y, "Hourly rate", Peso(r.HourlyRate));
            AddRow(ref y, "Days worked", r.DaysWorked.ToString("0.##"));
            AddRow(ref y, "Absences", r.Absences.ToString("0.##"));
            AddRow(ref y, "Overtime hours", r.OvertimeHours.ToString("0.##"));

            AddHeader(ref y, "EARNINGS");
            AddRow(ref y, $"Basic pay ({PayrollSettings.StandardWorkDays} days)", Peso(r.BasicPay));
            AddRow(ref y, "Overtime pay", Peso(r.OvertimePay));
            AddRow(ref y, "Gross pay", Peso(r.GrossPay), bold: true);

            AddHeader(ref y, "DEDUCTIONS");
            AddRow(ref y, "Absence", Peso(r.AbsenceDeduction));
            AddRow(ref y, "SSS", Peso(r.Sss));
            AddRow(ref y, "PhilHealth", Peso(r.PhilHealth));
            AddRow(ref y, "Pag-IBIG", Peso(r.PagIbig));
            AddRow(ref y, "Withholding tax", Peso(r.Tax));
            AddRow(ref y, "Total deductions", Peso(r.TotalDeductions), bold: true);

            pnlBreakdown.ResumeLayout();
        }

        // Ipinapakita ang larawan nang hindi nilo-lock ang file
        private void SetPhoto(string? path)
        {
            picDetailPhoto.Image?.Dispose();
            picDetailPhoto.Image = null;

            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
                using var temp = Image.FromStream(stream);
                picDetailPhoto.Image = new Bitmap(temp);
            }
            catch
            {
                // Kung sira ang larawan, blangko na lang ang ipapakita
                picDetailPhoto.Image = null;
            }
        }

        private void ClearBreakdown()
        {
            pnlBreakdown.SuspendLayout();
            foreach (Control c in pnlBreakdown.Controls.Cast<Control>().ToList())
            {
                pnlBreakdown.Controls.Remove(c);
                c.Dispose();
            }
            pnlBreakdown.ResumeLayout();
        }

        private void AddHeader(ref int y, string text)
        {
            y += 6;
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 74, 127),
                AutoSize = false,
                Location = new Point(0, y),
                Size = new Size(pnlBreakdown.Width, 20)
            };
            pnlBreakdown.Controls.Add(lbl);
            y += 20;
        }

        private void AddRow(ref int y, string caption, string value, bool bold = false)
        {
            var font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular);
            Color color = bold ? Color.FromArgb(11, 35, 73) : Color.FromArgb(107, 139, 168);

            var left = new Label
            {
                Text = caption,
                Font = font,
                ForeColor = color,
                AutoSize = false,
                Location = new Point(0, y),
                Size = new Size(pnlBreakdown.Width / 2 + 20, 21)
            };

            var right = new Label
            {
                Text = value,
                Font = font,
                ForeColor = Color.FromArgb(11, 35, 73),
                AutoSize = false,
                TextAlign = ContentAlignment.TopRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Size = new Size(pnlBreakdown.Width / 2 - 20, 21)
            };
            right.Location = new Point(pnlBreakdown.Width - right.Width, y);

            pnlBreakdown.Controls.Add(left);
            pnlBreakdown.Controls.Add(right);
            y += 21;
        }

        private static string Peso(decimal amount) => "₱" + amount.ToString("N2");

        private void btnPayslip_Click(object? sender, EventArgs e)
        {
            PayrollResult? r = GetSelected();
            if (r == null)
            {
                MessageBox.Show("Choose Employee.", "Payslip",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new PayslipForm(r, dtpMonth.Value.ToString("MMMM yyyy"));
            form.ShowDialog(FindForm());
        }
    }
}