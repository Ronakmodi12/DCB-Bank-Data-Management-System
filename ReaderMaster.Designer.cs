namespace DCB_Bank
{
    partial class ReaderMaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReaderMaster));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnSaveLocMaster = new System.Windows.Forms.Button();
            this.txtLocationNameLocMaster = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblLocationMasterLoc = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbLocationTypeLocMaster = new System.Windows.Forms.ComboBox();
            this.Column4 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvLocationMaster = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtReaderInactive = new System.Windows.Forms.TextBox();
            this.btnRefreshStatus = new System.Windows.Forms.Button();
            this.txtReaderActive = new System.Windows.Forms.TextBox();
            this.txtTotalReaders = new System.Windows.Forms.TextBox();
            this.dgvReaderHealth = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvReaderMaster = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewButtonColumn1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblReaderId = new System.Windows.Forms.Label();
            this.chkStatus = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnSaveReaders = new System.Windows.Forms.Button();
            this.txtReaderLocationName = new System.Windows.Forms.TextBox();
            this.txtReaderPort = new System.Windows.Forms.TextBox();
            this.txtReaderIp = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocationMaster)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderHealth)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderMaster)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSaveLocMaster
            // 
            this.btnSaveLocMaster.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveLocMaster.Location = new System.Drawing.Point(45, 98);
            this.btnSaveLocMaster.Name = "btnSaveLocMaster";
            this.btnSaveLocMaster.Size = new System.Drawing.Size(271, 38);
            this.btnSaveLocMaster.TabIndex = 2;
            this.btnSaveLocMaster.Text = "Save";
            this.btnSaveLocMaster.UseVisualStyleBackColor = true;
            // 
            // txtLocationNameLocMaster
            // 
            this.txtLocationNameLocMaster.Location = new System.Drawing.Point(45, 56);
            this.txtLocationNameLocMaster.Margin = new System.Windows.Forms.Padding(4);
            this.txtLocationNameLocMaster.Name = "txtLocationNameLocMaster";
            this.txtLocationNameLocMaster.Size = new System.Drawing.Size(271, 20);
            this.txtLocationNameLocMaster.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblLocationMasterLoc);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnSaveLocMaster);
            this.groupBox1.Controls.Add(this.cmbLocationTypeLocMaster);
            this.groupBox1.Controls.Add(this.txtLocationNameLocMaster);
            this.groupBox1.Location = new System.Drawing.Point(47, 289);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(706, 149);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Location Master";
            // 
            // lblLocationMasterLoc
            // 
            this.lblLocationMasterLoc.AutoSize = true;
            this.lblLocationMasterLoc.Location = new System.Drawing.Point(7, 17);
            this.lblLocationMasterLoc.Name = "lblLocationMasterLoc";
            this.lblLocationMasterLoc.Size = new System.Drawing.Size(13, 13);
            this.lblLocationMasterLoc.TabIndex = 4;
            this.lblLocationMasterLoc.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Location Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(342, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Location Type :";
            // 
            // cmbLocationTypeLocMaster
            // 
            this.cmbLocationTypeLocMaster.FormattingEnabled = true;
            this.cmbLocationTypeLocMaster.Items.AddRange(new object[] {
            "OFFICE",
            "RECORD ROOM",
            "INDOOR",
            "OUTDOOR",
            "VAULT"});
            this.cmbLocationTypeLocMaster.Location = new System.Drawing.Point(345, 55);
            this.cmbLocationTypeLocMaster.Name = "cmbLocationTypeLocMaster";
            this.cmbLocationTypeLocMaster.Size = new System.Drawing.Size(271, 21);
            this.cmbLocationTypeLocMaster.TabIndex = 1;
            // 
            // Column4
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "Delete";
            this.Column4.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column4.FillWeight = 80.31126F;
            this.Column4.HeaderText = "Delete";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column4.Text = "Delete";
            this.Column4.UseColumnTextForButtonValue = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "LocationType";
            this.Column3.FillWeight = 105.0739F;
            this.Column3.HeaderText = "Location Type";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "LocationName";
            this.Column2.FillWeight = 162.4366F;
            this.Column2.HeaderText = "Location Name";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Id";
            this.Column1.FillWeight = 52.17826F;
            this.Column1.HeaderText = "Id";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // dgvLocationMaster
            // 
            this.dgvLocationMaster.AllowUserToAddRows = false;
            this.dgvLocationMaster.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvLocationMaster.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvLocationMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLocationMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocationMaster.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvLocationMaster.Location = new System.Drawing.Point(47, 33);
            this.dgvLocationMaster.Name = "dgvLocationMaster";
            this.dgvLocationMaster.ReadOnly = true;
            this.dgvLocationMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLocationMaster.Size = new System.Drawing.Size(706, 244);
            this.dgvLocationMaster.TabIndex = 2;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox5);
            this.tabPage3.Controls.Add(this.dgvReaderHealth);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(977, 488);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Reader Health Status";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.label13);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.txtReaderInactive);
            this.groupBox5.Controls.Add(this.btnRefreshStatus);
            this.groupBox5.Controls.Add(this.txtReaderActive);
            this.groupBox5.Controls.Add(this.txtTotalReaders);
            this.groupBox5.Location = new System.Drawing.Point(3, 358);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(956, 111);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Reader Status";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(23, 29);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(162, 16);
            this.label10.TabIndex = 1;
            this.label10.Text = "Total No. of Readers :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(374, 29);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(133, 16);
            this.label13.TabIndex = 1;
            this.label13.Text = "Reader InActive :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(198, 29);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(118, 16);
            this.label14.TabIndex = 1;
            this.label14.Text = "Reader Active :";
            // 
            // txtReaderInactive
            // 
            this.txtReaderInactive.BackColor = System.Drawing.Color.Black;
            this.txtReaderInactive.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReaderInactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtReaderInactive.Location = new System.Drawing.Point(377, 49);
            this.txtReaderInactive.Margin = new System.Windows.Forms.Padding(4);
            this.txtReaderInactive.Name = "txtReaderInactive";
            this.txtReaderInactive.Size = new System.Drawing.Size(155, 40);
            this.txtReaderInactive.TabIndex = 3;
            this.txtReaderInactive.Text = "000";
            this.txtReaderInactive.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnRefreshStatus
            // 
            this.btnRefreshStatus.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshStatus.Image = ((System.Drawing.Image)(resources.GetObject("btnRefreshStatus.Image")));
            this.btnRefreshStatus.Location = new System.Drawing.Point(620, 28);
            this.btnRefreshStatus.Name = "btnRefreshStatus";
            this.btnRefreshStatus.Size = new System.Drawing.Size(149, 62);
            this.btnRefreshStatus.TabIndex = 0;
            this.btnRefreshStatus.Text = "Check";
            this.btnRefreshStatus.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnRefreshStatus.UseVisualStyleBackColor = true;
            this.btnRefreshStatus.Click += new System.EventHandler(this.btnRefreshStatus_Click_1);
            // 
            // txtReaderActive
            // 
            this.txtReaderActive.BackColor = System.Drawing.Color.Black;
            this.txtReaderActive.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReaderActive.ForeColor = System.Drawing.Color.Lime;
            this.txtReaderActive.Location = new System.Drawing.Point(201, 49);
            this.txtReaderActive.Margin = new System.Windows.Forms.Padding(4);
            this.txtReaderActive.Name = "txtReaderActive";
            this.txtReaderActive.Size = new System.Drawing.Size(155, 40);
            this.txtReaderActive.TabIndex = 2;
            this.txtReaderActive.Text = "000";
            this.txtReaderActive.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTotalReaders
            // 
            this.txtTotalReaders.BackColor = System.Drawing.Color.Black;
            this.txtTotalReaders.Font = new System.Drawing.Font("Verdana", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalReaders.ForeColor = System.Drawing.Color.Yellow;
            this.txtTotalReaders.Location = new System.Drawing.Point(26, 49);
            this.txtTotalReaders.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalReaders.Name = "txtTotalReaders";
            this.txtTotalReaders.Size = new System.Drawing.Size(155, 40);
            this.txtTotalReaders.TabIndex = 1;
            this.txtTotalReaders.Text = "000";
            this.txtTotalReaders.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvReaderHealth
            // 
            this.dgvReaderHealth.AllowUserToAddRows = false;
            this.dgvReaderHealth.AllowUserToDeleteRows = false;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvReaderHealth.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvReaderHealth.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReaderHealth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReaderHealth.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12});
            this.dgvReaderHealth.Location = new System.Drawing.Point(3, 3);
            this.dgvReaderHealth.Name = "dgvReaderHealth";
            this.dgvReaderHealth.ReadOnly = true;
            this.dgvReaderHealth.Size = new System.Drawing.Size(956, 349);
            this.dgvReaderHealth.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "ReaderIp";
            this.dataGridViewTextBoxColumn10.FillWeight = 97.36713F;
            this.dataGridViewTextBoxColumn10.HeaderText = "Reader IP";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "ReaderLocationName";
            this.dataGridViewTextBoxColumn11.FillWeight = 134.9972F;
            this.dataGridViewTextBoxColumn11.HeaderText = "Reader Name";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "LocationType";
            this.dataGridViewTextBoxColumn12.FillWeight = 87.32442F;
            this.dataGridViewTextBoxColumn12.HeaderText = "Reading Status";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvReaderMaster);
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(977, 488);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Reader Master";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvReaderMaster
            // 
            this.dgvReaderMaster.AllowUserToAddRows = false;
            this.dgvReaderMaster.AllowUserToDeleteRows = false;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvReaderMaster.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvReaderMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReaderMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReaderMaster.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.Column5,
            this.Column7,
            this.dataGridViewButtonColumn1});
            this.dgvReaderMaster.Location = new System.Drawing.Point(6, 3);
            this.dgvReaderMaster.Name = "dgvReaderMaster";
            this.dgvReaderMaster.ReadOnly = true;
            this.dgvReaderMaster.Size = new System.Drawing.Size(965, 277);
            this.dgvReaderMaster.TabIndex = 6;
            this.dgvReaderMaster.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReaderMaster_CellClick_1);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id";
            this.dataGridViewTextBoxColumn1.FillWeight = 49.34502F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ReaderIp";
            this.dataGridViewTextBoxColumn2.FillWeight = 133.0641F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Reader IP";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ReaderPort";
            this.dataGridViewTextBoxColumn3.FillWeight = 81.82162F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Reader Port";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "ReaderLocationName";
            this.Column5.FillWeight = 166.5582F;
            this.Column5.HeaderText = "Reader Location Name";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "ReaderStatus";
            this.Column7.FillWeight = 62.81245F;
            this.Column7.HeaderText = "Status";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewButtonColumn1
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.Format = "Delete";
            this.dataGridViewButtonColumn1.DefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridViewButtonColumn1.FillWeight = 63.95939F;
            this.dataGridViewButtonColumn1.HeaderText = "Delete";
            this.dataGridViewButtonColumn1.Name = "dataGridViewButtonColumn1";
            this.dataGridViewButtonColumn1.ReadOnly = true;
            this.dataGridViewButtonColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewButtonColumn1.Text = "Delete";
            this.dataGridViewButtonColumn1.UseColumnTextForButtonValue = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblReaderId);
            this.groupBox3.Controls.Add(this.chkStatus);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.btnSaveReaders);
            this.groupBox3.Controls.Add(this.txtReaderLocationName);
            this.groupBox3.Controls.Add(this.txtReaderPort);
            this.groupBox3.Controls.Add(this.txtReaderIp);
            this.groupBox3.Location = new System.Drawing.Point(3, 286);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(968, 185);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Reader Master";
            // 
            // lblReaderId
            // 
            this.lblReaderId.AutoSize = true;
            this.lblReaderId.Location = new System.Drawing.Point(3, 19);
            this.lblReaderId.Name = "lblReaderId";
            this.lblReaderId.Size = new System.Drawing.Size(15, 16);
            this.lblReaderId.TabIndex = 5;
            this.lblReaderId.Text = "0";
            // 
            // chkStatus
            // 
            this.chkStatus.AutoSize = true;
            this.chkStatus.Location = new System.Drawing.Point(355, 42);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(64, 20);
            this.chkStatus.TabIndex = 4;
            this.chkStatus.Text = "Active";
            this.chkStatus.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(28, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 16);
            this.label6.TabIndex = 1;
            this.label6.Text = "Reader Location Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(34, 71);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Reader Port";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(34, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 16);
            this.label8.TabIndex = 1;
            this.label8.Text = "Reader IP";
            // 
            // btnSaveReaders
            // 
            this.btnSaveReaders.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveReaders.Location = new System.Drawing.Point(335, 126);
            this.btnSaveReaders.Name = "btnSaveReaders";
            this.btnSaveReaders.Size = new System.Drawing.Size(145, 38);
            this.btnSaveReaders.TabIndex = 5;
            this.btnSaveReaders.Text = "Save";
            this.btnSaveReaders.UseVisualStyleBackColor = true;
            this.btnSaveReaders.Click += new System.EventHandler(this.btnSaveReaders_Click_1);
            // 
            // txtReaderLocationName
            // 
            this.txtReaderLocationName.Location = new System.Drawing.Point(31, 141);
            this.txtReaderLocationName.Margin = new System.Windows.Forms.Padding(4);
            this.txtReaderLocationName.Name = "txtReaderLocationName";
            this.txtReaderLocationName.Size = new System.Drawing.Size(271, 22);
            this.txtReaderLocationName.TabIndex = 2;
            // 
            // txtReaderPort
            // 
            this.txtReaderPort.Location = new System.Drawing.Point(31, 91);
            this.txtReaderPort.Margin = new System.Windows.Forms.Padding(4);
            this.txtReaderPort.Name = "txtReaderPort";
            this.txtReaderPort.Size = new System.Drawing.Size(271, 22);
            this.txtReaderPort.TabIndex = 1;
            // 
            // txtReaderIp
            // 
            this.txtReaderIp.Location = new System.Drawing.Point(31, 42);
            this.txtReaderIp.Margin = new System.Windows.Forms.Padding(4);
            this.txtReaderIp.Name = "txtReaderIp";
            this.txtReaderIp.Size = new System.Drawing.Size(271, 22);
            this.txtReaderIp.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(2, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(985, 517);
            this.tabControl1.TabIndex = 4;
            // 
            // ReaderMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1005, 527);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.dgvLocationMaster);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ReaderMaster";
            this.Text = "Reader Master";
            this.Load += new System.EventHandler(this.LocationMaster_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocationMaster)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderHealth)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderMaster)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Button btnSaveLocMaster;
        public System.Windows.Forms.TextBox txtLocationNameLocMaster;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblLocationMasterLoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbLocationTypeLocMaster;
        private System.Windows.Forms.DataGridViewButtonColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridView dgvLocationMaster;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        public System.Windows.Forms.TextBox txtReaderInactive;
        public System.Windows.Forms.Button btnRefreshStatus;
        public System.Windows.Forms.TextBox txtReaderActive;
        public System.Windows.Forms.TextBox txtTotalReaders;
        private System.Windows.Forms.DataGridView dgvReaderHealth;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.Button btnSaveReaders;
        public System.Windows.Forms.TextBox txtReaderLocationName;
        public System.Windows.Forms.TextBox txtReaderPort;
        public System.Windows.Forms.TextBox txtReaderIp;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Label lblReaderId;
        private System.Windows.Forms.DataGridView dgvReaderMaster;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column7;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn1;
    }
}