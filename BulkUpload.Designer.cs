namespace DCB_Bank
{
    partial class BulkUpload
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
            this.txtFile = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnUpload = new Guna.UI2.WinForms.Guna2Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnUploadData = new Guna.UI2.WinForms.Guna2Button();
            this.btnDownloadFormat = new Guna.UI2.WinForms.Guna2Button();
            this.btnExport = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDataCount = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InwardNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerLoan_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FileLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LinkLoan_Account_No6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SourcingBranch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TagID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Location = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFile
            // 
            this.txtFile.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFile.DefaultText = "";
            this.txtFile.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFile.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFile.DisabledState.Parent = this.txtFile;
            this.txtFile.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFile.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFile.FocusedState.Parent = this.txtFile;
            this.txtFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFile.ForeColor = System.Drawing.Color.Black;
            this.txtFile.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFile.HoverState.Parent = this.txtFile;
            this.txtFile.Location = new System.Drawing.Point(16, 26);
            this.txtFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFile.Name = "txtFile";
            this.txtFile.PasswordChar = '\0';
            this.txtFile.PlaceholderText = "Choose File\r\n";
            this.txtFile.SelectedText = "";
            this.txtFile.ShadowDecoration.Parent = this.txtFile;
            this.txtFile.Size = new System.Drawing.Size(699, 38);
            this.txtFile.TabIndex = 0;
            // 
            // btnUpload
            // 
            this.btnUpload.CheckedState.Parent = this.btnUpload;
            this.btnUpload.CustomImages.Parent = this.btnUpload;
            this.btnUpload.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpload.ForeColor = System.Drawing.Color.White;
            this.btnUpload.HoverState.Parent = this.btnUpload;
            this.btnUpload.Location = new System.Drawing.Point(751, 17);
            this.btnUpload.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.ShadowDecoration.Parent = this.btnUpload;
            this.btnUpload.Size = new System.Drawing.Size(152, 49);
            this.btnUpload.TabIndex = 1;
            this.btnUpload.Text = "Choose File";
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnClear
            // 
            this.btnClear.CheckedState.Parent = this.btnClear;
            this.btnClear.CustomImages.Parent = this.btnClear;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.HoverState.Parent = this.btnClear;
            this.btnClear.Location = new System.Drawing.Point(913, 17);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.ShadowDecoration.Parent = this.btnClear;
            this.btnClear.Size = new System.Drawing.Size(152, 49);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.InwardNumber,
            this.CustomerName,
            this.CustomerLoan_No,
            this.CustomerID,
            this.FileLocation,
            this.LinkLoan_Account_No1,
            this.LinkLoan_Account_No2,
            this.LinkLoan_Account_No3,
            this.LinkLoan_Account_No4,
            this.LinkLoan_Account_No5,
            this.LinkLoan_Account_No6,
            this.ProductName,
            this.SourcingBranch,
            this.TagID,
            this.Location});
            this.dataGridView1.Location = new System.Drawing.Point(16, 89);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1300, 500);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnUploadData
            // 
            this.btnUploadData.CheckedState.Parent = this.btnUploadData;
            this.btnUploadData.CustomImages.Parent = this.btnUploadData;
            this.btnUploadData.FillColor = System.Drawing.Color.Green;
            this.btnUploadData.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadData.ForeColor = System.Drawing.Color.White;
            this.btnUploadData.HoverState.Parent = this.btnUploadData;
            this.btnUploadData.Location = new System.Drawing.Point(1164, 596);
            this.btnUploadData.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUploadData.Name = "btnUploadData";
            this.btnUploadData.ShadowDecoration.Parent = this.btnUploadData;
            this.btnUploadData.Size = new System.Drawing.Size(152, 42);
            this.btnUploadData.TabIndex = 5;
            this.btnUploadData.Text = "Upload ";
            this.btnUploadData.Click += new System.EventHandler(this.btnUploadData_Click);
            // 
            // btnDownloadFormat
            // 
            this.btnDownloadFormat.CheckedState.Parent = this.btnDownloadFormat;
            this.btnDownloadFormat.CustomImages.Parent = this.btnDownloadFormat;
            this.btnDownloadFormat.FillColor = System.Drawing.Color.Green;
            this.btnDownloadFormat.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownloadFormat.ForeColor = System.Drawing.Color.White;
            this.btnDownloadFormat.HoverState.Parent = this.btnDownloadFormat;
            this.btnDownloadFormat.Location = new System.Drawing.Point(1164, 15);
            this.btnDownloadFormat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDownloadFormat.Name = "btnDownloadFormat";
            this.btnDownloadFormat.ShadowDecoration.Parent = this.btnDownloadFormat;
            this.btnDownloadFormat.Size = new System.Drawing.Size(133, 52);
            this.btnDownloadFormat.TabIndex = 6;
            this.btnDownloadFormat.Text = "Download Format";
            this.btnDownloadFormat.Visible = false;
            this.btnDownloadFormat.Click += new System.EventHandler(this.btnDownloadFormat_Click);
            // 
            // btnExport
            // 
            this.btnExport.CheckedState.Parent = this.btnExport;
            this.btnExport.CustomImages.Parent = this.btnExport;
            this.btnExport.FillColor = System.Drawing.Color.Green;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.HoverState.Parent = this.btnExport;
            this.btnExport.Location = new System.Drawing.Point(16, 596);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.ShadowDecoration.Parent = this.btnExport;
            this.btnExport.Size = new System.Drawing.Size(117, 42);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Export";
            this.btnExport.Visible = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(537, 610);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 25);
            this.label3.TabIndex = 30;
            this.label3.Text = "Total Entries :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblDataCount
            // 
            this.lblDataCount.AutoSize = true;
            this.lblDataCount.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCount.Location = new System.Drawing.Point(699, 606);
            this.lblDataCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDataCount.Name = "lblDataCount";
            this.lblDataCount.Size = new System.Drawing.Size(34, 32);
            this.lblDataCount.TabIndex = 29;
            this.lblDataCount.Text = "0";
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 125;
            // 
            // InwardNumber
            // 
            this.InwardNumber.HeaderText = "InwardNumber";
            this.InwardNumber.MinimumWidth = 6;
            this.InwardNumber.Name = "InwardNumber";
            this.InwardNumber.ReadOnly = true;
            this.InwardNumber.Width = 125;
            // 
            // CustomerName
            // 
            this.CustomerName.HeaderText = "CustomerName";
            this.CustomerName.MinimumWidth = 6;
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            this.CustomerName.Width = 125;
            // 
            // CustomerLoan_No
            // 
            this.CustomerLoan_No.HeaderText = "CustomerLoan_No";
            this.CustomerLoan_No.MinimumWidth = 6;
            this.CustomerLoan_No.Name = "CustomerLoan_No";
            this.CustomerLoan_No.ReadOnly = true;
            this.CustomerLoan_No.Width = 125;
            // 
            // CustomerID
            // 
            this.CustomerID.HeaderText = "CustomerID";
            this.CustomerID.MinimumWidth = 6;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.ReadOnly = true;
            this.CustomerID.Width = 125;
            // 
            // FileLocation
            // 
            this.FileLocation.HeaderText = "FileLocation";
            this.FileLocation.MinimumWidth = 6;
            this.FileLocation.Name = "FileLocation";
            this.FileLocation.ReadOnly = true;
            this.FileLocation.Width = 125;
            // 
            // LinkLoan_Account_No1
            // 
            this.LinkLoan_Account_No1.HeaderText = "LinkLoan_Account_No1";
            this.LinkLoan_Account_No1.MinimumWidth = 6;
            this.LinkLoan_Account_No1.Name = "LinkLoan_Account_No1";
            this.LinkLoan_Account_No1.ReadOnly = true;
            this.LinkLoan_Account_No1.Width = 125;
            // 
            // LinkLoan_Account_No2
            // 
            this.LinkLoan_Account_No2.HeaderText = "LinkLoan_Account_No2";
            this.LinkLoan_Account_No2.MinimumWidth = 6;
            this.LinkLoan_Account_No2.Name = "LinkLoan_Account_No2";
            this.LinkLoan_Account_No2.ReadOnly = true;
            this.LinkLoan_Account_No2.Width = 125;
            // 
            // LinkLoan_Account_No3
            // 
            this.LinkLoan_Account_No3.HeaderText = "LinkLoan_Account_No3";
            this.LinkLoan_Account_No3.MinimumWidth = 6;
            this.LinkLoan_Account_No3.Name = "LinkLoan_Account_No3";
            this.LinkLoan_Account_No3.ReadOnly = true;
            this.LinkLoan_Account_No3.Width = 125;
            // 
            // LinkLoan_Account_No4
            // 
            this.LinkLoan_Account_No4.HeaderText = "LinkLoan_Account_No4";
            this.LinkLoan_Account_No4.MinimumWidth = 6;
            this.LinkLoan_Account_No4.Name = "LinkLoan_Account_No4";
            this.LinkLoan_Account_No4.ReadOnly = true;
            this.LinkLoan_Account_No4.Width = 125;
            // 
            // LinkLoan_Account_No5
            // 
            this.LinkLoan_Account_No5.HeaderText = "LinkLoan_Account_No5";
            this.LinkLoan_Account_No5.MinimumWidth = 6;
            this.LinkLoan_Account_No5.Name = "LinkLoan_Account_No5";
            this.LinkLoan_Account_No5.ReadOnly = true;
            this.LinkLoan_Account_No5.Width = 125;
            // 
            // LinkLoan_Account_No6
            // 
            this.LinkLoan_Account_No6.HeaderText = "LinkLoan_Account_No6";
            this.LinkLoan_Account_No6.MinimumWidth = 6;
            this.LinkLoan_Account_No6.Name = "LinkLoan_Account_No6";
            this.LinkLoan_Account_No6.ReadOnly = true;
            this.LinkLoan_Account_No6.Width = 125;
            // 
            // ProductName
            // 
            this.ProductName.HeaderText = "ProductName";
            this.ProductName.MinimumWidth = 6;
            this.ProductName.Name = "ProductName";
            this.ProductName.ReadOnly = true;
            this.ProductName.Width = 125;
            // 
            // SourcingBranch
            // 
            this.SourcingBranch.HeaderText = "SourcingBranch";
            this.SourcingBranch.MinimumWidth = 6;
            this.SourcingBranch.Name = "SourcingBranch";
            this.SourcingBranch.ReadOnly = true;
            this.SourcingBranch.Width = 125;
            // 
            // TagID
            // 
            this.TagID.HeaderText = "TagID";
            this.TagID.MinimumWidth = 6;
            this.TagID.Name = "TagID";
            this.TagID.ReadOnly = true;
            this.TagID.Width = 125;
            // 
            // Location
            // 
            this.Location.HeaderText = "Location";
            this.Location.MinimumWidth = 6;
            this.Location.Name = "Location";
            this.Location.ReadOnly = true;
            this.Location.Width = 125;
            // 
            // BulkUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1332, 649);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblDataCount);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnDownloadFormat);
            this.Controls.Add(this.btnUploadData);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.txtFile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "BulkUpload";
            this.Text = "Bulk Upload";
            this.Load += new System.EventHandler(this.BulkUpload_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtFile;
        private Guna.UI2.WinForms.Guna2Button btnUpload;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Guna.UI2.WinForms.Guna2Button btnUploadData;
        private Guna.UI2.WinForms.Guna2Button btnDownloadFormat;
        private Guna.UI2.WinForms.Guna2Button btnExport;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDataCount;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn InwardNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerLoan_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No1;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No2;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No3;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No4;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No5;
        private System.Windows.Forms.DataGridViewTextBoxColumn LinkLoan_Account_No6;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SourcingBranch;
        private System.Windows.Forms.DataGridViewTextBoxColumn TagID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Location;
    }
}