namespace payrollfinals.Forms
{
    partial class AttendancePage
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            lblShowing = new Label();
            dgvAttendance = new Guna.UI2.WinForms.Guna2DataGridView();
            btnExport = new Guna.UI2.WinForms.Guna2Button();
            dtpMonth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            lblTitle = new Label();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCard.BorderColor = Color.FromArgb(197, 224, 239);
            pnlCard.BorderRadius = 12;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(lblShowing);
            pnlCard.Controls.Add(dgvAttendance);
            pnlCard.Controls.Add(btnExport);
            pnlCard.Controls.Add(dtpMonth);
            pnlCard.Controls.Add(txtSearch);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.CustomizableEdges = customizableEdges7;
            pnlCard.FillColor = Color.White;
            pnlCard.Location = new Point(20, 26);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlCard.Size = new Size(1085, 654);
            pnlCard.TabIndex = 0;
            // 
            // lblShowing
            // 
            lblShowing.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblShowing.AutoSize = true;
            lblShowing.BackColor = Color.Transparent;
            lblShowing.ForeColor = Color.FromArgb(107, 139, 168);
            lblShowing.Location = new Point(16, 609);
            lblShowing.Name = "lblShowing";
            lblShowing.Size = new Size(145, 15);
            lblShowing.TabIndex = 5;
            lblShowing.Text = "Showing 0 of 0 employees";
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dgvAttendance.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 246, 251);
            dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SteelBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAttendance.ColumnHeadersHeight = 40;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(11, 35, 73);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAttendance.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAttendance.GridColor = Color.FromArgb(197, 224, 239);
            dgvAttendance.Location = new Point(16, 110);
            dgvAttendance.MultiSelect = false;
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersVisible = false;
            dgvAttendance.RowTemplate.Height = 40;
            dgvAttendance.Size = new Size(1053, 484);
            dgvAttendance.TabIndex = 4;
            dgvAttendance.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(241, 246, 251);
            dgvAttendance.ThemeStyle.GridColor = Color.FromArgb(197, 224, 239);
            dgvAttendance.ThemeStyle.HeaderStyle.BackColor = Color.SteelBlue;
            dgvAttendance.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvAttendance.ThemeStyle.HeaderStyle.Height = 40;
            dgvAttendance.ThemeStyle.ReadOnly = true;
            dgvAttendance.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvAttendance.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(11, 35, 73);
            dgvAttendance.ThemeStyle.RowsStyle.Height = 40;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.BorderRadius = 10;
            btnExport.CustomizableEdges = customizableEdges1;
            btnExport.DisabledState.BorderColor = Color.DarkGray;
            btnExport.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExport.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExport.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExport.FillColor = Color.FromArgb(0, 74, 127);
            btnExport.Font = new Font("Segoe UI", 9F);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(923, 49);
            btnExport.Name = "btnExport";
            btnExport.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnExport.Size = new Size(144, 38);
            btnExport.TabIndex = 3;
            btnExport.Text = "Export Report";
            // 
            // dtpMonth
            // 
            dtpMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpMonth.BackColor = Color.Transparent;
            dtpMonth.BorderColor = Color.FromArgb(107, 139, 168);
            dtpMonth.BorderRadius = 10;
            dtpMonth.Checked = true;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.CustomizableEdges = customizableEdges3;
            dtpMonth.FillColor = Color.White;
            dtpMonth.Font = new Font("Segoe UI", 9F);
            dtpMonth.ForeColor = Color.FromArgb(11, 35, 73);
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.Location = new Point(713, 50);
            dtpMonth.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpMonth.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpMonth.Name = "dtpMonth";
            dtpMonth.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dtpMonth.Size = new Size(200, 38);
            dtpMonth.TabIndex = 2;
            dtpMonth.Value = new DateTime(2026, 12, 4, 10, 6, 55, 719);
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Transparent;
            txtSearch.BorderColor = Color.FromArgb(107, 139, 168);
            txtSearch.BorderRadius = 18;
            txtSearch.CustomizableEdges = customizableEdges5;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.IconRightSize = new Size(0, 0);
            txtSearch.Location = new Point(16, 51);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Employee...";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtSearch.Size = new Size(380, 38);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(11, 35, 73);
            lblTitle.Location = new Point(16, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(130, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Employee List";
            // 
            // AttendancePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 246, 251);
            Controls.Add(pnlCard);
            Name = "AttendancePage";
            Size = new Size(1125, 699);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnExport;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpMonth;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAttendance;
        public Label lblShowing;
    }
}
