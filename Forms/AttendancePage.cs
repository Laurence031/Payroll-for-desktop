using System.Diagnostics;
using System.Text;
using payrollfinals.Data;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Forms
{
    public partial class AttendancePage : UserControl
    {
        private readonly ApiEmployeeRepository _employees = new ApiEmployeeRepository();
        private readonly ApiAttendanceRepository _attendance = new ApiAttendanceRepository();

        private List<Employee> _all = new List<Employee>();
        private Dictionary<string, AttendanceSummary> _summaries =
            new Dictionary<string, AttendanceSummary>();
        private bool _loaded = false;

        public AttendancePage()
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

            // -= muna para isang beses lang tumakbo
            btnExport.Click -= btnExport_Click;
            btnExport.Click += btnExport_Click;

            RefreshData();
        }

        // ---------- Grid ----------
        private void SetupGrid()
        {
            dgvAttendance.Columns.Clear();
            dgvAttendance.Columns.Add("colNo", "#");
            dgvAttendance.Columns.Add("colName", "Name");
            dgvAttendance.Columns.Add("colPosition", "Position");
            dgvAttendance.Columns.Add("colHours", "Hours Worked");
            dgvAttendance.Columns.Add("colOvertime", "Overtime");
            dgvAttendance.Columns.Add("colDays", "Days Worked");
            dgvAttendance.Columns.Add("colAbsences", "Absences");

            dgvAttendance.Columns["colNo"]!.FillWeight = 8;
            dgvAttendance.Columns["colName"]!.FillWeight = 30;
            dgvAttendance.Columns["colPosition"]!.FillWeight = 22;
            dgvAttendance.Columns["colHours"]!.FillWeight = 16;
            dgvAttendance.Columns["colOvertime"]!.FillWeight = 14;
            dgvAttendance.Columns["colDays"]!.FillWeight = 14;
            dgvAttendance.Columns["colAbsences"]!.FillWeight = 14;

            foreach (string name in new[] { "colNo", "colHours", "colOvertime", "colDays", "colAbsences" })
                dgvAttendance.Columns[name]!.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
        }

        // Kinukuha ulit ang data mula sa database at ipinapakita
        public void RefreshData()
        {
            int year = dtpMonth.Value.Year;
            int month = dtpMonth.Value.Month;

            _all = _employees.GetAll();
            List<AttendanceRecord> records = _attendance.GetAllByMonth(year, month);
            _summaries = AttendanceCalculator.SummarizeAll(_all, year, month, records);

            ShowList();
        }

        private void ShowList()
        {
            if (dgvAttendance.Columns.Count == 0) SetupGrid();

            string keyword = txtSearch.Text.Trim();

            IEnumerable<Employee> list = _all;
            if (keyword.Length > 0)
                list = list.Where(x =>
                    x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.Position.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            dgvAttendance.Rows.Clear();
            int number = 1;
            foreach (Employee emp in list)
            {
                AttendanceSummary s = _summaries[emp.Id];
                int index = dgvAttendance.Rows.Add(
                    number++,
                    emp.Name,
                    emp.Position,
                    s.HoursWorked.ToString("0.00"),
                    s.OvertimeHours.ToString("0.00"),
                    s.DaysWorked,
                    s.Absences);
                dgvAttendance.Rows[index].Tag = emp.Id;
            }

            int count = dgvAttendance.Rows.Count;
            lblShowing.Text = count == 0
                ? "Showing 0 of 0 employees"
                : $"Showing 1 - {count} of {count} employees";
        }

        // ---------- Export ----------
        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export Attendance Report",
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"Attendance_{dtpMonth.Value:yyyy-MM}.csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();

                // Header
                sb.AppendLine(string.Join(",",
                    dgvAttendance.Columns.Cast<DataGridViewColumn>()
                        .Select(c => Csv(c.HeaderText))));

                // Mga row na kasalukuyang nakikita sa listahan
                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    sb.AppendLine(string.Join(",",
                        row.Cells.Cast<DataGridViewCell>()
                            .Select(c => Csv(Convert.ToString(c.Value) ?? ""))));
                }

                // UTF-8 na may BOM para tama ang pagbasa ng Excel
                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                DialogResult open = MessageBox.Show(
                    "Your Data has been exported, do you want to open it?", "Export Report",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button2);

                if (open == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Your data could not be exported.\n\n" + ex.Message, "Export Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nilalagyan ng quotes ang value kung may comma, quote, o bagong linya
        private static string Csv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}