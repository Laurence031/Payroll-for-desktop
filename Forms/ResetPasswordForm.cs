using Guna.UI2.WinForms;
using payrollfinals.Data;
using payrollfinals.Models;
using payrollfinals.BusinessLogic;

namespace payrollfinals.Forms
{
    public class ResetPasswordForm : Form
    {
        private readonly Employee _employee;
        private readonly IEmployeeRepository _repo = new ApiEmployeeRepository();
        private readonly Guna2TextBox _txtNew = new Guna2TextBox();
        private readonly Guna2TextBox _txtConfirm = new Guna2TextBox();

        public ResetPasswordForm(Employee employee)
        {
            _employee = employee;

            Text = "Reset Password";
            ClientSize = new Size(400, 300);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            var title = new Label
            {
                Text = "Reset Password",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(11, 35, 73),
                Location = new Point(24, 18),
                AutoSize = true
            };

            var name = new Label
            {
                Text = "Employee: " + employee.Name,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(107, 139, 168),
                Location = new Point(26, 58),
                AutoSize = true
            };

            SetupBox(_txtNew, "New password", 96);
            SetupBox(_txtConfirm, "Confirm new password", 148);

            var btnSave = new Guna2Button
            {
                Text = "Save Password",
                Location = new Point(24, 220),
                Size = new Size(172, 44),
                FillColor = Color.FromArgb(0, 74, 127),
                ForeColor = Color.White,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSave.Click += (s, e) => Save();

            var btnCancel = new Guna2Button
            {
                Text = "Cancel",
                Location = new Point(204, 220),
                Size = new Size(172, 44),
                FillColor = Color.FromArgb(107, 139, 168),
                ForeColor = Color.White,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { title, name, _txtNew, _txtConfirm, btnSave, btnCancel });
        }

        private static void SetupBox(Guna2TextBox box, string placeholder, int y)
        {
            box.PlaceholderText = placeholder;
            box.UseSystemPasswordChar = true;
            box.Location = new Point(24, y);
            box.Size = new Size(352, 38);
            box.BorderRadius = 8;
            box.BorderColor = Color.FromArgb(197, 224, 239);
        }

        private void Save()
        {
            if (_txtNew.Text.Length < 6)
            {
                MessageBox.Show("Ang password ay dapat 6 na character o higit pa.",
                    "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_txtNew.Text != _txtConfirm.Text)
            {
                MessageBox.Show("Hindi magkapareho ang dalawang password.",
                    "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _employee.PasswordHash = PasswordHasher.Hash(_txtNew.Text);
            _repo.Update(_employee, _txtNew.Text);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}