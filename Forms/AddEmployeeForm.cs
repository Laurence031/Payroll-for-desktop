using payrollfinals.Data;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Forms
{
    public partial class AddEmployeeForm : Form
    {
        private readonly IEmployeeRepository _repo = new ApiEmployeeRepository();
        private readonly Employee? _existing;      // may laman kapag Edit
        private string _resumeSource = "";
        private string _psaSource = "";
        private string _photoSource = "";

        // Para sa Add
        public AddEmployeeForm() : this(null) { }

        // Para sa Add (null) o Edit (may Employee)
        public AddEmployeeForm(Employee? existing)
        {
            InitializeComponent();
            _existing = existing;

            btnUploadPhoto.Click += (s, e) =>
            {
                string? file = ChooseFile("Images|*.jpg;*.jpeg;*.png");
                if (file == null) return;
                _photoSource = file;
                ShowPhoto(file);
            };

            btnUploadResume.Click += (s, e) =>
            {
                string? file = ChooseFile("PDF or image|*.pdf;*.jpg;*.jpeg;*.png");
                if (file == null) return;
                _resumeSource = file;
                lblResumeFile.Text = Path.GetFileName(file);
            };

            btnUploadPsa.Click += (s, e) =>
            {
                string? file = ChooseFile("PDF or image|*.pdf;*.jpg;*.jpeg;*.png");
                if (file == null) return;
                _psaSource = file;
                lblPsaFile.Text = Path.GetFileName(file);
            };

            dtpBirthday.ValueChanged += (s, e) => UpdateAge();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            if (_existing == null)
            {
                dtpBirthday.Value = DateTime.Today.AddYears(-25);
            }
            else
            {
                LoadExisting(_existing);
            }
            UpdateAge();
        }

        // Nilalagay ang datos ng employee sa form (Edit)
        private void LoadExisting(Employee emp)
        {
            Text = "Edit Employee";
            lblFormTitle.Text = "Edit Employee";
            btnSave.Text = "Save Changes";

            txtFullName.Text = emp.Name;
            txtPosition.Text = emp.Position;
            txtDepartment.Text = emp.Department;
            txtDailyRate.Text = emp.DailyRate.ToString("0.##");
            dtpBirthday.Value = emp.Birthday;
            dtpDateHired.Value = emp.DateHired;
            txtUsername.Text = emp.Username;

            txtPassword.PlaceholderText = "New password (leave blank to keep)";

            lblResumeFile.Text = File.Exists(emp.ResumePath)
                ? Path.GetFileName(emp.ResumePath) : "No file chosen";
            lblPsaFile.Text = File.Exists(emp.PsaPath)
                ? Path.GetFileName(emp.PsaPath) : "No file chosen";

            ShowPhoto(emp.PhotoPath);
        }

        // Ipinapakita ang larawan nang hindi nilo-lock ang file
        private void ShowPhoto(string? path)
        {
            picPhoto.Image?.Dispose();
            picPhoto.Image = null;

            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var temp = Image.FromStream(stream);
            picPhoto.Image = new Bitmap(temp);
        }

        private void UpdateAge()
        {
            DateTime b = dtpBirthday.Value.Date;
            int age = DateTime.Today.Year - b.Year;
            if (b > DateTime.Today.AddYears(-age)) age--;
            lblAge.Text = "Age: " + age;
        }

        private string? ChooseFile(string filter)
        {
            ofdFile.Filter = filter;
            return ofdFile.ShowDialog() == DialogResult.OK ? ofdFile.FileName : null;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            bool editing = _existing != null;
            string rateText = txtDailyRate.Text.Replace("₱", "").Replace(",", "").Trim();

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { Warn("Enter full Name."); return; }
            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            { Warn("Enter position."); return; }
            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            { Warn("Enter department."); return; }
            if (!decimal.TryParse(rateText, out decimal rate) || rate <= 0)
            { Warn("Enter valid daily rate (greater than 0)."); return; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            { Warn("Enter username."); return; }
            if (_repo.UsernameExists(txtUsername.Text, _existing?.Id))
            { Warn("Username already exists."); return; }

            // Sa Add, kailangan ang password. Sa Edit, optional.
            bool hasNewPassword = txtPassword.Text.Length > 0;
            if ((!editing || hasNewPassword) && txtPassword.Text.Length < 6)
            { Warn("Password must be at least 6 characters long."); return; }

            var emp = new Employee
            {
                Name = txtFullName.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                DailyRate = rate,
                Birthday = dtpBirthday.Value.Date,
                DateHired = dtpDateHired.Value.Date,
                Username = txtUsername.Text.Trim()
            };

            if (editing)
            {
                emp.Id = _existing!.Id;
                emp.PasswordHash = hasNewPassword
                    ? PasswordHasher.Hash(txtPassword.Text)
                    : _existing.PasswordHash;
                emp.ResumePath = _existing.ResumePath;
                emp.PsaPath = _existing.PsaPath;
                emp.PhotoPath = _existing.PhotoPath;
            }
            else
            {
                emp.PasswordHash = PasswordHasher.Hash(txtPassword.Text);
            }

            // Kokopyahin lang ang file kapag may bagong pinili
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string folder = Path.Combine(appData, "PayrollFinals", "Documents", emp.Id);
            if (_resumeSource != "")
                emp.ResumePath = CopyDocument(_resumeSource, folder, "resume", emp.ResumePath);
            if (_psaSource != "")
                emp.PsaPath = CopyDocument(_psaSource, folder, "psa", emp.PsaPath);
            if (_photoSource != "")
                emp.PhotoPath = CopyDocument(_photoSource, folder, "photo", emp.PhotoPath);

            if (editing) _repo.Update(emp, hasNewPassword ? txtPassword.Text : null);
            else _repo.Add(emp, txtPassword.Text);

            DialogResult = DialogResult.OK;
            Close();
        }

        private static string CopyDocument(string source, string folder, string name, string oldPath)
        {
            Directory.CreateDirectory(folder);
            string dest = Path.Combine(folder, name + Path.GetExtension(source));

            if (!string.Equals(source, dest, StringComparison.OrdinalIgnoreCase))
                File.Copy(source, dest, true);

            // Burahin ang lumang file kung iba na ang pangalan o uri
            if (!string.IsNullOrEmpty(oldPath) && File.Exists(oldPath) &&
                !string.Equals(oldPath, dest, StringComparison.OrdinalIgnoreCase))
                File.Delete(oldPath);

            return dest;
        }

        private static void Warn(string message) =>
            MessageBox.Show(message, "Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}