namespace DCB_Bank
{
    partial class LocationChange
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridviewUpload = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblNewLocation = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbNewlocation = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnLocationChange = new Guna.UI2.WinForms.Guna2Button();
            this.btnExcelUpload = new Guna.UI2.WinForms.Guna2Button();
            this.txtOldLocation = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDataCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridviewUpload)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridviewUpload
            // 
            this.dataGridviewUpload.AllowUserToAddRows = false;
            this.dataGridviewUpload.AllowUserToDeleteRows = false;
            this.dataGridviewUpload.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridviewUpload.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridviewUpload.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridviewUpload.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridviewUpload.Location = new System.Drawing.Point(12, 12);
            this.dataGridviewUpload.Name = "dataGridviewUpload";
            this.dataGridviewUpload.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridviewUpload.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridviewUpload.Size = new System.Drawing.Size(337, 478);
            this.dataGridviewUpload.TabIndex = 0;
            this.dataGridviewUpload.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridviewUpload_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblNewLocation);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbNewlocation);
            this.groupBox1.Controls.Add(this.btnLocationChange);
            this.groupBox1.Location = new System.Drawing.Point(355, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(449, 278);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // lblNewLocation
            // 
            this.lblNewLocation.AutoSize = true;
            this.lblNewLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewLocation.ForeColor = System.Drawing.Color.Red;
            this.lblNewLocation.Location = new System.Drawing.Point(383, 93);
            this.lblNewLocation.Name = "lblNewLocation";
            this.lblNewLocation.Size = new System.Drawing.Size(15, 18);
            this.lblNewLocation.TabIndex = 11;
            this.lblNewLocation.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "New Location";
            // 
            // cmbNewlocation
            // 
            this.cmbNewlocation.Animated = true;
            this.cmbNewlocation.BackColor = System.Drawing.Color.Transparent;
            this.cmbNewlocation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbNewlocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewlocation.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbNewlocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbNewlocation.FocusedState.Parent = this.cmbNewlocation;
            this.cmbNewlocation.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.cmbNewlocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbNewlocation.HoverState.Parent = this.cmbNewlocation;
            this.cmbNewlocation.ItemHeight = 30;
            this.cmbNewlocation.Items.AddRange(new object[] {
            "At Jharsa",
            "At Turbhe"});
            this.cmbNewlocation.ItemsAppearance.Parent = this.cmbNewlocation;
            this.cmbNewlocation.Location = new System.Drawing.Point(148, 83);
            this.cmbNewlocation.Name = "cmbNewlocation";
            this.cmbNewlocation.ShadowDecoration.Parent = this.cmbNewlocation;
            this.cmbNewlocation.Size = new System.Drawing.Size(229, 36);
            this.cmbNewlocation.TabIndex = 5;
            // 
            // btnLocationChange
            // 
            this.btnLocationChange.CheckedState.Parent = this.btnLocationChange;
            this.btnLocationChange.CustomImages.Parent = this.btnLocationChange;
            this.btnLocationChange.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.btnLocationChange.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocationChange.ForeColor = System.Drawing.Color.White;
            this.btnLocationChange.HoverState.Parent = this.btnLocationChange;
            this.btnLocationChange.Location = new System.Drawing.Point(148, 157);
            this.btnLocationChange.Name = "btnLocationChange";
            this.btnLocationChange.ShadowDecoration.Parent = this.btnLocationChange;
            this.btnLocationChange.Size = new System.Drawing.Size(229, 45);
            this.btnLocationChange.TabIndex = 4;
            this.btnLocationChange.Text = "Location Change";
            this.btnLocationChange.Click += new System.EventHandler(this.btnLocationChange_Click);
            // 
            // btnExcelUpload
            // 
            this.btnExcelUpload.CheckedState.Parent = this.btnExcelUpload;
            this.btnExcelUpload.CustomImages.Parent = this.btnExcelUpload;
            this.btnExcelUpload.FillColor = System.Drawing.Color.Green;
            this.btnExcelUpload.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcelUpload.ForeColor = System.Drawing.Color.White;
            this.btnExcelUpload.HoverState.Parent = this.btnExcelUpload;
            this.btnExcelUpload.Location = new System.Drawing.Point(698, 54);
            this.btnExcelUpload.Name = "btnExcelUpload";
            this.btnExcelUpload.ShadowDecoration.Parent = this.btnExcelUpload;
            this.btnExcelUpload.Size = new System.Drawing.Size(106, 34);
            this.btnExcelUpload.TabIndex = 3;
            this.btnExcelUpload.Text = "Excel Upload";
            this.btnExcelUpload.Click += new System.EventHandler(this.btnExcelUpload_Click);
            // 
            // txtOldLocation
            // 
            this.txtOldLocation.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOldLocation.Location = new System.Drawing.Point(736, 8);
            this.txtOldLocation.Multiline = true;
            this.txtOldLocation.Name = "txtOldLocation";
            this.txtOldLocation.ReadOnly = true;
            this.txtOldLocation.Size = new System.Drawing.Size(31, 10);
            this.txtOldLocation.TabIndex = 7;
            this.txtOldLocation.Visible = false;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.Color.White;
            this.textBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(355, 54);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(327, 34);
            this.textBox3.TabIndex = 8;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(624, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 8;
            this.label1.Text = "Old File Location";
            this.label1.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(771, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(33, 20);
            this.textBox1.TabIndex = 6;
            this.textBox1.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(658, 429);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 18);
            this.label3.TabIndex = 28;
            this.label3.Text = ":Total Entries :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblDataCount
            // 
            this.lblDataCount.AutoSize = true;
            this.lblDataCount.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCount.Location = new System.Drawing.Point(702, 457);
            this.lblDataCount.Name = "lblDataCount";
            this.lblDataCount.Size = new System.Drawing.Size(27, 25);
            this.lblDataCount.TabIndex = 27;
            this.lblDataCount.Text = "0";
            // 
            // LocationChange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(829, 502);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblDataCount);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOldLocation);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridviewUpload);
            this.Controls.Add(this.btnExcelUpload);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "LocationChange";
            this.Text = "LocationChange";
            this.Load += new System.EventHandler(this.LocationChange_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridviewUpload)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridviewUpload;
        private System.Windows.Forms.GroupBox groupBox1;
        private Guna.UI2.WinForms.Guna2ComboBox cmbNewlocation;
        private Guna.UI2.WinForms.Guna2Button btnLocationChange;
        private Guna.UI2.WinForms.Guna2Button btnExcelUpload;
        private System.Windows.Forms.TextBox txtOldLocation;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNewLocation;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDataCount;
    }
}