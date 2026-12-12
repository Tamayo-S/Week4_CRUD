namespace Week4_CRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlInformation = new Panel();
            btnSaveSetting = new Button();
            txtYearLevel = new TextBox();
            lblYearLevel = new Label();
            txtCourse = new TextBox();
            lblCourse = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtStudentId = new TextBox();
            lblStudentId = new Label();
            lblInformation = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblStatus = new Label();
            dgvStudents = new DataGridView();
            btnExport = new Button();
            pnlHeader.SuspendLayout();
            pnlInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.MediumPurple;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1028, 100);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.Location = new Point(28, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(292, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and organize student information.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(25, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(264, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Records";
            // 
            // pnlInformation
            // 
            pnlInformation.BackColor = Color.White;
            pnlInformation.BorderStyle = BorderStyle.FixedSingle;
            pnlInformation.Controls.Add(btnSaveSetting);
            pnlInformation.Controls.Add(txtYearLevel);
            pnlInformation.Controls.Add(lblYearLevel);
            pnlInformation.Controls.Add(txtCourse);
            pnlInformation.Controls.Add(lblCourse);
            pnlInformation.Controls.Add(txtFullName);
            pnlInformation.Controls.Add(lblFullName);
            pnlInformation.Controls.Add(txtStudentId);
            pnlInformation.Controls.Add(lblStudentId);
            pnlInformation.Controls.Add(lblInformation);
            pnlInformation.Location = new Point(25, 135);
            pnlInformation.Name = "pnlInformation";
            pnlInformation.Size = new Size(320, 354);
            pnlInformation.TabIndex = 1;
            // 
            // btnSaveSetting
            // 
            btnSaveSetting.Location = new Point(258, 191);
            btnSaveSetting.Name = "btnSaveSetting";
            btnSaveSetting.Size = new Size(42, 20);
            btnSaveSetting.TabIndex = 6;
            btnSaveSetting.Text = "Save Setting";
            btnSaveSetting.UseVisualStyleBackColor = true;
            btnSaveSetting.Click += btnSaveSetting_Click;
            // 
            // txtYearLevel
            // 
            txtYearLevel.Location = new Point(20, 279);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.PlaceholderText = "Enter year level (1-4)";
            txtYearLevel.Size = new Size(280, 23);
            txtYearLevel.TabIndex = 2;
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblYearLevel.Location = new Point(20, 259);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(70, 17);
            lblYearLevel.TabIndex = 5;
            lblYearLevel.Text = "Year Level";
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(20, 214);
            txtCourse.MaxLength = 20;
            txtCourse.Name = "txtCourse";
            txtCourse.PlaceholderText = "Enter course";
            txtCourse.Size = new Size(280, 23);
            txtCourse.TabIndex = 1;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(20, 194);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(50, 17);
            lblCourse.TabIndex = 4;
            lblCourse.Text = "Course";
            lblCourse.Click += lblCourse_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(20, 150);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter full name";
            txtFullName.Size = new Size(280, 23);
            txtFullName.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(20, 130);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(71, 17);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Full Name";
            // 
            // txtStudentId
            // 
            txtStudentId.BackColor = Color.FromArgb(239, 237, 242);
            txtStudentId.Location = new Point(20, 85);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.PlaceholderText = "Auto-generated";
            txtStudentId.ReadOnly = true;
            txtStudentId.Size = new Size(280, 23);
            txtStudentId.TabIndex = 2;
            txtStudentId.TabStop = false;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentId.Location = new Point(20, 65);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(74, 17);
            lblStudentId.TabIndex = 1;
            lblStudentId.Text = "Student ID";
            // 
            // lblInformation
            // 
            lblInformation.AutoSize = true;
            lblInformation.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInformation.ForeColor = Color.FromArgb(66, 54, 80);
            lblInformation.Location = new Point(20, 15);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(196, 25);
            lblInformation.TabIndex = 0;
            lblInformation.Text = "Student Information";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumPurple;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(375, 444);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 45);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(232, 221, 248);
            btnUpdate.Location = new Point(531, 444);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 45);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(248, 223, 231);
            btnDelete.ForeColor = Color.FromArgb(163, 65, 86);
            btnDelete.Location = new Point(687, 444);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 45);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(231, 229, 235);
            btnClear.ForeColor = Color.FromArgb(86, 81, 94);
            btnClear.Location = new Point(843, 444);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 45);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(101, 68, 155);
            lblStatus.Location = new Point(25, 646);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(86, 17);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(375, 135);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(618, 303);
            dgvStudents.TabIndex = 1;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(192, 255, 192);
            btnExport.Location = new Point(567, 504);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(246, 34);
            btnExport.TabIndex = 7;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 250);
            ClientSize = new Size(1028, 661);
            Controls.Add(btnExport);
            Controls.Add(dgvStudents);
            Controls.Add(lblStatus);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(pnlInformation);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Queue Management System";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlInformation.ResumeLayout(false);
            pnlInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblSubtitle;
        private Label lblTitle;
        private Panel pnlInformation;
        private Label lblFullName;
        private TextBox txtStudentId;
        private Label lblStudentId;
        private Label lblInformation;
        private TextBox txtCourse;
        private Label lblCourse;
        private TextBox txtFullName;
        private TextBox txtYearLevel;
        private Label lblYearLevel;
        private ContextMenuStrip contextMenuStrip1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblStatus;
        private DataGridView dgvStudents;
        private Button btnSaveSetting;
        private Button btnExport;
    }
}
