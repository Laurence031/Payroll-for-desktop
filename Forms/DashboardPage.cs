using System.Diagnostics;
using payrollfinals.Data;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Forms
{
    public partial class DashboardPage : UserControl
    {
        private readonly ApiEmployeeRepository _employees = new ApiEmployeeRepository();
        private readonly ApiAttendanceRepository _attendance = new ApiAttendanceRepository();
        private readonly PayrollCalculator _calculator = new PayrollCalculator();

        private List<Employee> _all = new List<Employee>();
        private bool _loaded = false;

        public DashboardPage()
        {
            InitializeComponent();
        }

        // Walang laman na methods na nakakabit sa designer
        private void DashboardPage_Load(object? sender, EventArgs e) { }
        private void lblPasswordValue_Click(object? sender, EventArgs e) { }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || _loaded) return;
            _loaded = true;

            SetupGrid();

            txtSearchEmployee.TextChanged += (s, ev) => ShowList();
            dgvEmployees.SelectionChanged += (s, ev) => ShowDetails(GetSelected());
            btnViewResume.Click += (s, ev) => OpenFile(GetSelected()?.ResumePath);
            btnViewPsa.Click += (s, ev) => OpenFile(GetSelected()?.PsaPath);

            // Tinatanggal muna ang posibleng kopya mula sa designer, para isang beses lang tumakbo
            btnAddEmployee.Click -= btnAddEmployee_Click;
            btnAddEmployee.Click += btnAddEmployee_Click;

            btnDeleteEmployee.Click -= btnDeleteEmployee_Click;
            btnDeleteEmployee.Click += btnDeleteEmployee_Click;

            btnEditEmployee.Click -= btnEditEmployee_Click;
            btnEditEmployee.Click += btnEditEmployee_Click;
            btnResetPassword.Click -= btnResetPassword_Click;
            btnResetPassword.Click += btnResetPassword_Click;


            RefreshAll();
        }

        // ---------- Grid ----------
        private void SetupGrid()
        {
            dgvEmployees.Columns.Clear();
            dgvEmployees.Columns.Add("colNo", "#");
            dgvEmployees.Columns.Add("colName", "Full Name");
            dgvEmployees.Columns.Add("colPosition", "Position");
            dgvEmployees.Columns.Add("colDepartment", "Department");

            dgvEmployees.Columns["colNo"]!.FillWeight = 12;
            dgvEmployees.Columns["colName"]!.FillWeight = 40;
            dgvEmployees.Columns["colPosition"]!.FillWeight = 28;
            dgvEmployees.Columns["colDepartment"]!.FillWeight = 28;
        }

        private void RefreshAll()
        {
            _all = _employees.GetAll();
            ShowList();
            ShowCards();
        }

        private void ShowList()
        {
            // Siguraduhing may columns na bago magdagdag ng row
            if (dgvEmployees.Columns.Count == 0) SetupGrid();

            string keyword = txtSearchEmployee.Text.Trim();

            IEnumerable<Employee> list = _all;
            if (keyword.Length > 0)
                list = list.Where(x =>
                    x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.Position.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.Department.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            dgvEmployees.Rows.Clear();
            int number = 1;
            foreach (Employee emp in list)
            {
                int index = dgvEmployees.Rows.Add(number++, emp.Name, emp.Position, emp.Department);
                dgvEmployees.Rows[index].Tag = emp.Id;
            }

            if (dgvEmployees.Rows.Count == 0) ShowDetails(null);
        }

        private Employee? GetSelected()
        {
            if (dgvEmployees.CurrentRow?.Tag is string id)
                return _all.FirstOrDefault(x => x.Id == id);
            return null;
        }

        // ---------- 3 cards ----------
        private void ShowCards()
        {
            int year = DateTime.Today.Year;
            int month = DateTime.Today.Month;

            var records = _attendance.GetAllByMonth(year, month);
            var summaries = AttendanceCalculator.SummarizeAll(_all, year, month, records);

            decimal gross = 0, deductions = 0;
            foreach (Employee emp in _all)
            {
                PayrollInput input = AttendanceCalculator.ToPayrollInput(summaries[emp.Id]);
                PayrollResult result = _calculator.Compute(emp, input);
                gross += result.GrossPay;
                deductions += result.TotalDeductions;
            }

            lblEmployeesCount.Text = _all.Count.ToString();
            lblGrossAmount.Text = "₱" + gross.ToString("N2");
            lblDeductionsAmount.Text = "₱" + deductions.ToString("N2");
        }

        // ---------- Details panel ----------
        private void ShowDetails(Employee? emp)
        {
            if (emp == null)
            {
                lblDetailName.Text = "Select an employee";
                lblDetailSub.Text = "Position • Department";
                lblAgeValue.Text = "-";
                lblBirthdayValue.Text = "-";
                lblAccountValue.Text = "-";
                lblDepartmentValue.Text = "-";
                lblDateHiredValue.Text = "-";
                lblDailyRateValue.Text = "-";
            }
            else
            {
                lblDetailName.Text = emp.Name;
                lblDetailSub.Text = emp.Position + " • " + emp.Department;
                lblAgeValue.Text = emp.Age.ToString();
                lblBirthdayValue.Text = emp.Birthday.ToString("MMMM d, yyyy");
                lblAccountValue.Text = emp.Username;
                lblDepartmentValue.Text = emp.Department;
                lblDateHiredValue.Text = emp.DateHired.ToString("MMMM d, yyyy");
                lblDailyRateValue.Text = "₱" + emp.DailyRate.ToString("N2");
            }

            lblPasswordValue.Text = "********";   // laging nakatago
            btnViewResume.Enabled = emp != null && File.Exists(emp.ResumePath);
            btnViewPsa.Enabled = emp != null && File.Exists(emp.PsaPath);

            SetPhoto(emp?.PhotoPath);
        }

        // Ipinapakita ang larawan nang hindi nilo-lock ang file
        private void SetPhoto(string? path)
        {
            picDetailPhoto.Image?.Dispose();
            picDetailPhoto.Image = null;

            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var temp = Image.FromStream(stream);
            picDetailPhoto.Image = new Bitmap(temp);
        }

        private static void OpenFile(string? path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Walang file na naka-upload.", "View File");
                return;
            }
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }

        // ---------- Add Employee ----------
        private void btnAddEmployee_Click(object? sender, EventArgs e)
        {
            using var form = new AddEmployeeForm();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                RefreshAll();
        }

        // ---------- Delete Employee ----------
        private void btnDeleteEmployee_Click(object? sender, EventArgs e)
        {
            Employee? emp = GetSelected();
            if (emp == null)
            {
                MessageBox.Show("Pumili muna ng employee na buburahin.", "Delete");
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"Sigurado ka bang buburahin si {emp.Name}?\n\n" +
                "Buburahin din ang attendance at mga file (Resume/PSA) niya. " +
                "Hindi na ito maibabalik.",
                "Delete Employee",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            // Bitawan muna ang larawan para mabura ang folder
            SetPhoto(null);

            _employees.Delete(emp.Id);

            string folder = Path.Combine(DocumentPaths.Root, "Documents", emp.Id);
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);

            RefreshAll();
        }

        // ---------- Edit Employee ----------
        private void btnEditEmployee_Click(object? sender, EventArgs e)
        {
            Employee? emp = GetSelected();
            if (emp == null)
            {
                MessageBox.Show("Pumili muna ng employee na ie-edit.", "Edit");
                return;
            }

            using var form = new AddEmployeeForm(emp);
            if (form.ShowDialog(FindForm()) != DialogResult.OK) return;

            RefreshAll();

            // Piliin ulit ang employee na kaka-edit lang
            foreach (DataGridViewRow row in dgvEmployees.Rows)
            {
                if (row.Tag is string id && id == emp.Id)
                {
                    dgvEmployees.CurrentCell = row.Cells[1];
                    break;
                }
            }
        }

        // ---------- Reset Password ----------
        private void btnResetPassword_Click(object? sender, EventArgs e)
        {
            Employee? emp = GetSelected();
            if (emp == null)
            {
                MessageBox.Show("Pumili muna ng employee.", "Reset Password");
                return;
            }

            using var form = new ResetPasswordForm(emp);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                MessageBox.Show("Na-reset na ang password ni " + emp.Name + ".", "Reset Password");
        }
    }
}