using payrollfinals.Models;
using payrollfinals.BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace payrollfinals.Forms
{
    public partial class PayslipForm : Form
    {
        public PayslipForm(PayrollResult result, string period)
        {
            Text = "Payslip";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 640);
            BackColor = Color.FromArgb(241, 246, 251);

            var header = new Label
            {
                Text = "Payslip",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(11, 35, 73),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Location = new Point(0, 0),
                Size = new Size(420, 52)
            };

            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(11, 35, 73),
                Font = new Font("Consolas", 10F),
                TabStop = false,
                Location = new Point(16, 68),
                Size = new Size(388, 502),
                Text = PayslipFormatter.Format(result, period)
            };

            var btnClose = new Button
            {
                Text = "Close",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 74, 127),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(16, 586),
                Size = new Size(388, 40),
                DialogResult = DialogResult.OK
            };
            btnClose.FlatAppearance.BorderSize = 0;

            Controls.Add(header);
            Controls.Add(txt);
            Controls.Add(btnClose);

            // Enter o Esc ay isasara ang form
            AcceptButton = btnClose;
            CancelButton = btnClose;

            // Para hindi naka-highlight ang buong teksto pagbukas
            Shown += (s, e) =>
            {
                txt.SelectionStart = 0;
                txt.SelectionLength = 0;
                btnClose.Focus();
            };
        }
    }
}
