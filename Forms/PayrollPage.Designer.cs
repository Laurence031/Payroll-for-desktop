namespace payrollfinals.Forms
{
    partial class PayrollPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlList = new Guna.UI2.WinForms.Guna2Panel();
            dgvPayroll = new Guna.UI2.WinForms.Guna2DataGridView();
            dtpMonth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            lblTitle = new Label();
            pnlDetails = new Guna.UI2.WinForms.Guna2Panel();
            btnPayslip = new Guna.UI2.WinForms.Guna2Button();
            picDetailPhoto = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            pnlNetPay = new Guna.UI2.WinForms.Guna2Panel();
            lblNetPayValue = new Label();
            lblNetPayCaption = new Label();
            pnlBreakdown = new Guna.UI2.WinForms.Guna2Panel();
            sepDetails = new Guna.UI2.WinForms.Guna2Separator();
            lblDetailSub = new Label();
            lblDetailName = new Label();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayroll).BeginInit();
            pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailPhoto).BeginInit();
            pnlNetPay.SuspendLayout();
            SuspendLayout();
            // 
            // pnlList
            // 
            pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlList.BorderColor = Color.FromArgb(197, 224, 239);
            pnlList.BorderRadius = 12;
            pnlList.BorderThickness = 1;
            pnlList.Controls.Add(dgvPayroll);
            pnlList.Controls.Add(dtpMonth);
            pnlList.Controls.Add(txtSearch);
            pnlList.Controls.Add(lblTitle);
            pnlList.CustomizableEdges = customizableEdges5;
            pnlList.FillColor = Color.White;
            pnlList.Location = new Point(20, 44);
            pnlList.Name = "pnlList";
            pnlList.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlList.Size = new Size(745, 607);
            pnlList.TabIndex = 0;
            // 
            // dgvPayroll
            // 
            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.AllowUserToDeleteRows = false;
            dgvPayroll.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 246, 251);
            dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPayroll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 74, 127);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPayroll.ColumnHeadersHeight = 48;
            dgvPayroll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(11, 35, 73);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPayroll.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPayroll.GridColor = Color.FromArgb(197, 224, 239);
            dgvPayroll.Location = new Point(16, 100);
            dgvPayroll.Name = "dgvPayroll";
            dgvPayroll.ReadOnly = true;
            dgvPayroll.RowHeadersVisible = false;
            dgvPayroll.RowTemplate.Height = 40;
            dgvPayroll.Size = new Size(713, 447);
            dgvPayroll.TabIndex = 3;
            dgvPayroll.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(241, 246, 251);
            dgvPayroll.ThemeStyle.GridColor = Color.FromArgb(197, 224, 239);
            dgvPayroll.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(0, 74, 127);
            dgvPayroll.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvPayroll.ThemeStyle.HeaderStyle.Height = 48;
            dgvPayroll.ThemeStyle.ReadOnly = true;
            dgvPayroll.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvPayroll.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(11, 35, 73);
            dgvPayroll.ThemeStyle.RowsStyle.Height = 40;
            // 
            // dtpMonth
            // 
            dtpMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpMonth.BorderRadius = 10;
            dtpMonth.Checked = true;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.CustomizableEdges = customizableEdges1;
            dtpMonth.FillColor = Color.FromArgb(0, 74, 127);
            dtpMonth.Font = new Font("Segoe UI", 9F);
            dtpMonth.ForeColor = Color.White;
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.Location = new Point(561, 50);
            dtpMonth.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpMonth.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpMonth.Name = "dtpMonth";
            dtpMonth.ShadowDecoration.CustomizableEdges = customizableEdges2;
            dtpMonth.Size = new Size(168, 38);
            dtpMonth.TabIndex = 2;
            dtpMonth.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            dtpMonth.Value = new DateTime(2026, 12, 4, 10, 32, 34, 974);
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Transparent;
            txtSearch.BorderColor = Color.FromArgb(107, 139, 168);
            txtSearch.BorderRadius = 18;
            txtSearch.CustomizableEdges = customizableEdges3;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(16, 50);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Employee...";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtSearch.Size = new Size(230, 38);
            txtSearch.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(11, 35, 73);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(70, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Payroll";
            // 
            // pnlDetails
            // 
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlDetails.BorderColor = Color.FromArgb(197, 224, 239);
            pnlDetails.BorderRadius = 12;
            pnlDetails.BorderThickness = 1;
            pnlDetails.Controls.Add(btnPayslip);
            pnlDetails.Controls.Add(picDetailPhoto);
            pnlDetails.Controls.Add(pnlNetPay);
            pnlDetails.Controls.Add(pnlBreakdown);
            pnlDetails.Controls.Add(sepDetails);
            pnlDetails.Controls.Add(lblDetailSub);
            pnlDetails.Controls.Add(lblDetailName);
            pnlDetails.CustomizableEdges = customizableEdges14;
            pnlDetails.Location = new Point(781, 44);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.ShadowDecoration.CustomizableEdges = customizableEdges15;
            pnlDetails.Size = new Size(330, 607);
            pnlDetails.TabIndex = 1;
            // 
            // btnPayslip
            // 
            btnPayslip.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnPayslip.BorderRadius = 10;
            btnPayslip.CustomizableEdges = customizableEdges7;
            btnPayslip.DisabledState.BorderColor = Color.DarkGray;
            btnPayslip.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPayslip.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPayslip.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPayslip.FillColor = Color.FromArgb(0, 74, 127);
            btnPayslip.Font = new Font("Segoe UI", 9F);
            btnPayslip.ForeColor = Color.White;
            btnPayslip.Location = new Point(16, 551);
            btnPayslip.Name = "btnPayslip";
            btnPayslip.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnPayslip.Size = new Size(298, 38);
            btnPayslip.TabIndex = 4;
            btnPayslip.Text = "Generate Payslip";
            btnPayslip.Click += btnPayslip_Click;
            // 
            // picDetailPhoto
            // 
            picDetailPhoto.BackColor = Color.Silver;
            picDetailPhoto.ImageRotate = 0F;
            picDetailPhoto.Location = new Point(18, 14);
            picDetailPhoto.Name = "picDetailPhoto";
            picDetailPhoto.ShadowDecoration.CustomizableEdges = customizableEdges9;
            picDetailPhoto.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            picDetailPhoto.Size = new Size(64, 64);
            picDetailPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picDetailPhoto.TabIndex = 6;
            picDetailPhoto.TabStop = false;
            // 
            // pnlNetPay
            // 
            pnlNetPay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlNetPay.BorderRadius = 10;
            pnlNetPay.Controls.Add(lblNetPayValue);
            pnlNetPay.Controls.Add(lblNetPayCaption);
            pnlNetPay.CustomizableEdges = customizableEdges10;
            pnlNetPay.FillColor = Color.FromArgb(11, 35, 73);
            pnlNetPay.Location = new Point(16, 489);
            pnlNetPay.Name = "pnlNetPay";
            pnlNetPay.ShadowDecoration.CustomizableEdges = customizableEdges11;
            pnlNetPay.Size = new Size(298, 56);
            pnlNetPay.TabIndex = 5;
            // 
            // lblNetPayValue
            // 
            lblNetPayValue.AutoSize = true;
            lblNetPayValue.BackColor = Color.Transparent;
            lblNetPayValue.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetPayValue.ForeColor = Color.White;
            lblNetPayValue.Location = new Point(10, 21);
            lblNetPayValue.Name = "lblNetPayValue";
            lblNetPayValue.Size = new Size(74, 32);
            lblNetPayValue.TabIndex = 1;
            lblNetPayValue.Text = "₱0.00";
            // 
            // lblNetPayCaption
            // 
            lblNetPayCaption.AutoSize = true;
            lblNetPayCaption.BackColor = Color.Transparent;
            lblNetPayCaption.ForeColor = Color.FromArgb(197, 224, 239);
            lblNetPayCaption.Location = new Point(14, 6);
            lblNetPayCaption.Name = "lblNetPayCaption";
            lblNetPayCaption.Size = new Size(52, 15);
            lblNetPayCaption.TabIndex = 0;
            lblNetPayCaption.Text = "NET PAY";
            // 
            // pnlBreakdown
            // 
            pnlBreakdown.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBreakdown.BackColor = Color.White;
            pnlBreakdown.CustomizableEdges = customizableEdges12;
            pnlBreakdown.Location = new Point(16, 86);
            pnlBreakdown.Name = "pnlBreakdown";
            pnlBreakdown.ShadowDecoration.CustomizableEdges = customizableEdges13;
            pnlBreakdown.Size = new Size(298, 397);
            pnlBreakdown.TabIndex = 4;
            // 
            // sepDetails
            // 
            sepDetails.FillColor = Color.FromArgb(197, 224, 239);
            sepDetails.Location = new Point(16, 72);
            sepDetails.Name = "sepDetails";
            sepDetails.Size = new Size(298, 10);
            sepDetails.TabIndex = 4;
            // 
            // lblDetailSub
            // 
            lblDetailSub.AutoSize = true;
            lblDetailSub.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailSub.ForeColor = Color.FromArgb(107, 139, 168);
            lblDetailSub.Location = new Point(88, 39);
            lblDetailSub.Name = "lblDetailSub";
            lblDetailSub.Size = new Size(51, 15);
            lblDetailSub.TabIndex = 1;
            lblDetailSub.Text = "Position";
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Font = new Font("Segoe UI Semibold", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailName.ForeColor = Color.FromArgb(11, 35, 73);
            lblDetailName.Location = new Point(87, 16);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(159, 23);
            lblDetailName.TabIndex = 0;
            lblDetailName.Text = "Select an employee";
            // 
            // PayrollPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 246, 251);
            Controls.Add(pnlDetails);
            Controls.Add(pnlList);
            Name = "PayrollPage";
            Size = new Size(1125, 699);
            pnlList.ResumeLayout(false);
            pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayroll).EndInit();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailPhoto).EndInit();
            pnlNetPay.ResumeLayout(false);
            pnlNetPay.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlList;
        private Label lblTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvPayroll;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpMonth;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2Panel pnlDetails;
        private Guna.UI2.WinForms.Guna2Separator sepDetails;
        private Label lblDetailSub;
        private Label lblDetailName;
        private Guna.UI2.WinForms.Guna2Panel pnlBreakdown;
        private Guna.UI2.WinForms.Guna2Panel pnlNetPay;
        private Label lblNetPayValue;
        private Label lblNetPayCaption;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picDetailPhoto;
        private Guna.UI2.WinForms.Guna2Button btnPayslip;
    }
}
