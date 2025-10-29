namespace DCB_Bank
{
    partial class UserManagement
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblId = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chklstPermission = new System.Windows.Forms.CheckedListBox();
            this.btnRegistration = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkAllUser = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvUserRecords = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label2 = new System.Windows.Forms.Label();
            this.Deactive = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Registration = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileRetrival = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileReturn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ClosureAcknowledgements = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.BulkUpload = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.LocationChange = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileDetailsReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileSearchReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileRetievalReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.RegistrationReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FileTransferReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ClosureReport = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ExcelForHandled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.UserMgmt = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserRecords)).BeginInit();
            this.SuspendLayout();
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(-16, -44);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(13, 13);
            this.lblId.TabIndex = 5;
            this.lblId.Text = "0";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.txtName.Location = new System.Drawing.Point(144, 34);
            this.txtName.Margin = new System.Windows.Forms.Padding(5);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(251, 23);
            this.txtName.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.chklstPermission);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(627, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(303, 192);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "User Permissions :";
            // 
            // chklstPermission
            // 
            this.chklstPermission.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklstPermission.FormattingEnabled = true;
            this.chklstPermission.Items.AddRange(new object[] {
            "Registration",
            "File Retrieval",
            "File Revault",
            "Closure Acknowledgement",
            "Bulk Upload",
            "Location change",
            "File Details Report",
            "File Search Report",
            "File Retrieval Report",
            "Registration Report",
            "File Transfer Report",
            "Closure Report",
            "Excel for Handled",
            "User Management"});
            this.chklstPermission.Location = new System.Drawing.Point(6, 22);
            this.chklstPermission.Name = "chklstPermission";
            this.chklstPermission.Size = new System.Drawing.Size(291, 157);
            this.chklstPermission.TabIndex = 0;
            this.chklstPermission.SelectedIndexChanged += new System.EventHandler(this.chklstPermission_SelectedIndexChanged);
            // 
            // btnRegistration
            // 
            this.btnRegistration.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRegistration.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistration.ForeColor = System.Drawing.Color.White;
            this.btnRegistration.Location = new System.Drawing.Point(144, 127);
            this.btnRegistration.Name = "btnRegistration";
            this.btnRegistration.Size = new System.Drawing.Size(251, 41);
            this.btnRegistration.TabIndex = 5;
            this.btnRegistration.Text = "Register";
            this.btnRegistration.UseVisualStyleBackColor = false;
            this.btnRegistration.Click += new System.EventHandler(this.btnRegistration_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 70);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Domain ID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(82, 37);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Name :";
            // 
            // txtUserName
            // 
            this.txtUserName.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.txtUserName.Location = new System.Drawing.Point(144, 67);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(5);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(251, 23);
            this.txtUserName.TabIndex = 1;
            this.txtUserName.Leave += new System.EventHandler(this.txtUserName_Leave);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.chkAllUser);
            this.groupBox2.Controls.Add(this.txtName);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.btnRegistration);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtUserName);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(27, 21);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(960, 210);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "User Permissions :";
            // 
            // chkAllUser
            // 
            this.chkAllUser.AutoSize = true;
            this.chkAllUser.Location = new System.Drawing.Point(463, 33);
            this.chkAllUser.Name = "chkAllUser";
            this.chkAllUser.Size = new System.Drawing.Size(109, 19);
            this.chkAllUser.TabIndex = 0;
            this.chkAllUser.Text = "Get All Users";
            this.chkAllUser.UseVisualStyleBackColor = true;
            this.chkAllUser.CheckedChanged += new System.EventHandler(this.chkAllUser_CheckedChanged);
            this.chkAllUser.Click += new System.EventHandler(this.chkAllUser_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvUserRecords);
            this.groupBox3.Location = new System.Drawing.Point(19, 242);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(968, 273);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "User Records :";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // dgvUserRecords
            // 
            this.dgvUserRecords.AllowUserToAddRows = false;
            this.dgvUserRecords.AllowUserToDeleteRows = false;
            this.dgvUserRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgvUserRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUserRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Deactive,
            this.Column1,
            this.UName,
            this.UserName,
            this.Registration,
            this.FileRetrival,
            this.FileReturn,
            this.ClosureAcknowledgements,
            this.BulkUpload,
            this.LocationChange,
            this.FileDetailsReport,
            this.FileSearchReport,
            this.FileRetievalReport,
            this.RegistrationReport,
            this.FileTransferReport,
            this.ClosureReport,
            this.ExcelForHandled,
            this.UserMgmt});
            this.dgvUserRecords.Location = new System.Drawing.Point(8, 19);
            this.dgvUserRecords.Name = "dgvUserRecords";
            this.dgvUserRecords.ReadOnly = true;
            this.dgvUserRecords.Size = new System.Drawing.Size(953, 253);
            this.dgvUserRecords.TabIndex = 0;
            this.dgvUserRecords.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUserRecords_CellClick);
            this.dgvUserRecords.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUserRecords_CellContentClick);
            this.dgvUserRecords.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUserRecords_CellFormatting);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Green;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExport.Location = new System.Drawing.Point(880, 522);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 29);
            this.btnExport.TabIndex = 60;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(449, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "(Active / Deactive Users)";
            // 
            // Deactive
            // 
            this.Deactive.DataPropertyName = "Deactive";
            this.Deactive.HeaderText = "Deactive";
            this.Deactive.Name = "Deactive";
            this.Deactive.ReadOnly = true;
            this.Deactive.Text = "Deactive";
            this.Deactive.ToolTipText = "Deactive";
            this.Deactive.UseColumnTextForButtonValue = true;
            this.Deactive.Width = 56;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Id";
            this.Column1.HeaderText = "Id";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 41;
            // 
            // UName
            // 
            this.UName.DataPropertyName = "Name";
            this.UName.HeaderText = "Name";
            this.UName.Name = "UName";
            this.UName.ReadOnly = true;
            this.UName.Width = 60;
            // 
            // UserName
            // 
            this.UserName.DataPropertyName = "UserName";
            this.UserName.HeaderText = "User Name";
            this.UserName.Name = "UserName";
            this.UserName.ReadOnly = true;
            this.UserName.Width = 85;
            // 
            // Registration
            // 
            this.Registration.DataPropertyName = "Registration";
            this.Registration.HeaderText = "Registration";
            this.Registration.Name = "Registration";
            this.Registration.ReadOnly = true;
            this.Registration.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Registration.Width = 88;
            // 
            // FileRetrival
            // 
            this.FileRetrival.DataPropertyName = "FileRetieval";
            this.FileRetrival.HeaderText = "FileRetrival";
            this.FileRetrival.Name = "FileRetrival";
            this.FileRetrival.ReadOnly = true;
            this.FileRetrival.Width = 65;
            // 
            // FileReturn
            // 
            this.FileReturn.DataPropertyName = "FileRevault";
            this.FileReturn.HeaderText = "FileRevault";
            this.FileReturn.Name = "FileReturn";
            this.FileReturn.ReadOnly = true;
            this.FileReturn.Width = 66;
            // 
            // ClosureAcknowledgements
            // 
            this.ClosureAcknowledgements.DataPropertyName = "ClosureAcknowledgements";
            this.ClosureAcknowledgements.HeaderText = "ClosureAcknowledgements";
            this.ClosureAcknowledgements.Name = "ClosureAcknowledgements";
            this.ClosureAcknowledgements.ReadOnly = true;
            this.ClosureAcknowledgements.Width = 141;
            // 
            // BulkUpload
            // 
            this.BulkUpload.DataPropertyName = "BulkUpload";
            this.BulkUpload.HeaderText = "BulkUpload";
            this.BulkUpload.Name = "BulkUpload";
            this.BulkUpload.ReadOnly = true;
            this.BulkUpload.Width = 68;
            // 
            // LocationChange
            // 
            this.LocationChange.DataPropertyName = "LocationChange";
            this.LocationChange.HeaderText = "Loaction Change";
            this.LocationChange.Name = "LocationChange";
            this.LocationChange.ReadOnly = true;
            this.LocationChange.Width = 85;
            // 
            // FileDetailsReport
            // 
            this.FileDetailsReport.DataPropertyName = "FileDetailsReport";
            this.FileDetailsReport.HeaderText = "File Details Report";
            this.FileDetailsReport.Name = "FileDetailsReport";
            this.FileDetailsReport.ReadOnly = true;
            this.FileDetailsReport.Width = 89;
            // 
            // FileSearchReport
            // 
            this.FileSearchReport.DataPropertyName = "FileSearchReport";
            this.FileSearchReport.HeaderText = "File Search Report";
            this.FileSearchReport.Name = "FileSearchReport";
            this.FileSearchReport.ReadOnly = true;
            this.FileSearchReport.Width = 91;
            // 
            // FileRetievalReport
            // 
            this.FileRetievalReport.DataPropertyName = "FileRetievalReport";
            this.FileRetievalReport.HeaderText = "FileRetievalReport";
            this.FileRetievalReport.Name = "FileRetievalReport";
            this.FileRetievalReport.ReadOnly = true;
            // 
            // RegistrationReport
            // 
            this.RegistrationReport.DataPropertyName = "RegistrationReport";
            this.RegistrationReport.HeaderText = "Registration Report";
            this.RegistrationReport.Name = "RegistrationReport";
            this.RegistrationReport.ReadOnly = true;
            this.RegistrationReport.Width = 94;
            // 
            // FileTransferReport
            // 
            this.FileTransferReport.DataPropertyName = "FileTransferReport";
            this.FileTransferReport.HeaderText = "FileTransferReport";
            this.FileTransferReport.Name = "FileTransferReport";
            this.FileTransferReport.ReadOnly = true;
            // 
            // ClosureReport
            // 
            this.ClosureReport.DataPropertyName = "ClosureReport";
            this.ClosureReport.HeaderText = "Closure Report";
            this.ClosureReport.Name = "ClosureReport";
            this.ClosureReport.ReadOnly = true;
            this.ClosureReport.Width = 75;
            // 
            // ExcelForHandled
            // 
            this.ExcelForHandled.DataPropertyName = "ExcelForHandled";
            this.ExcelForHandled.HeaderText = "ExcelForHandled";
            this.ExcelForHandled.Name = "ExcelForHandled";
            this.ExcelForHandled.ReadOnly = true;
            this.ExcelForHandled.Width = 94;
            // 
            // UserMgmt
            // 
            this.UserMgmt.DataPropertyName = "UserMgmt";
            this.UserMgmt.HeaderText = "USerMgmt";
            this.UserMgmt.Name = "UserMgmt";
            this.UserMgmt.ReadOnly = true;
            this.UserMgmt.Width = 63;
            // 
            // UserManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(999, 557);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "UserManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Management";
            this.Load += new System.EventHandler(this.UserManagement_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserRecords)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label lblId;
        public System.Windows.Forms.TextBox txtName;
        public System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox chklstPermission;
        public System.Windows.Forms.Button btnRegistration;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtUserName;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.GroupBox groupBox3;
        public System.Windows.Forms.DataGridView dgvUserRecords;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.CheckBox chkAllUser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewButtonColumn Deactive;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn UName;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Registration;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileRetrival;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileReturn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ClosureAcknowledgements;
        private System.Windows.Forms.DataGridViewCheckBoxColumn BulkUpload;
        private System.Windows.Forms.DataGridViewCheckBoxColumn LocationChange;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileDetailsReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileSearchReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileRetievalReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn RegistrationReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn FileTransferReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ClosureReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ExcelForHandled;
        private System.Windows.Forms.DataGridViewCheckBoxColumn UserMgmt;
    }
}