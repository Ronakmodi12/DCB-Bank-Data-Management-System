namespace DCB_Bank
{
    partial class FileReturn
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dteReturnDate = new System.Windows.Forms.DateTimePicker();
            this.label22 = new System.Windows.Forms.Label();
            this.txtReturnDate1 = new System.Windows.Forms.TextBox();
            this.txtRetrievalDate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRequestorName = new System.Windows.Forms.TextBox();
            this.txtaprovalForm = new System.Windows.Forms.TextBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.txtBoxTagID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnScanTagID = new System.Windows.Forms.Button();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtLinkLoanACNo6 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtLinkLoanACNo5 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtLinkLoanACNo4 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtLinkLoanACNo3 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLinkLoanACNo2 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtSourcingBranch = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtLinkLoanACNo1 = new System.Windows.Forms.TextBox();
            this.txtFileLocation = new System.Windows.Forms.TextBox();
            this.txtCustomerLoanNo = new System.Windows.Forms.TextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtInwardNo = new System.Windows.Forms.TextBox();
            this.timerReader = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1.SuspendLayout();
            this.guna2GroupBox1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.dteReturnDate);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.txtReturnDate1);
            this.groupBox1.Controls.Add(this.txtRetrievalDate);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtRequestorName);
            this.groupBox1.Controls.Add(this.txtaprovalForm);
            this.groupBox1.Controls.Add(this.btnReturn);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(7, 358);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(985, 158);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "File Permission";
            // 
            // dteReturnDate
            // 
            this.dteReturnDate.CustomFormat = "yyyy-MM-dd";
            this.dteReturnDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dteReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dteReturnDate.Location = new System.Drawing.Point(548, 24);
            this.dteReturnDate.Margin = new System.Windows.Forms.Padding(4);
            this.dteReturnDate.Name = "dteReturnDate";
            this.dteReturnDate.Size = new System.Drawing.Size(209, 27);
            this.dteReturnDate.TabIndex = 87;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.ForeColor = System.Drawing.Color.Red;
            this.label22.Location = new System.Drawing.Point(523, 30);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(14, 16);
            this.label22.TabIndex = 86;
            this.label22.Text = "*";
            this.label22.Click += new System.EventHandler(this.label22_Click);
            // 
            // txtReturnDate1
            // 
            this.txtReturnDate1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnDate1.Location = new System.Drawing.Point(959, 10);
            this.txtReturnDate1.Margin = new System.Windows.Forms.Padding(4);
            this.txtReturnDate1.Multiline = true;
            this.txtReturnDate1.Name = "txtReturnDate1";
            this.txtReturnDate1.Size = new System.Drawing.Size(16, 26);
            this.txtReturnDate1.TabIndex = 84;
            this.txtReturnDate1.Visible = false;
            // 
            // txtRetrievalDate
            // 
            this.txtRetrievalDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRetrievalDate.Location = new System.Drawing.Point(167, 69);
            this.txtRetrievalDate.Margin = new System.Windows.Forms.Padding(4);
            this.txtRetrievalDate.Multiline = true;
            this.txtRetrievalDate.Name = "txtRetrievalDate";
            this.txtRetrievalDate.ReadOnly = true;
            this.txtRetrievalDate.Size = new System.Drawing.Size(254, 26);
            this.txtRetrievalDate.TabIndex = 83;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 75);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 17);
            this.label1.TabIndex = 82;
            this.label1.Text = "Retrieval Date";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 112);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 17);
            this.label8.TabIndex = 75;
            this.label8.Text = "Approval From";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(443, 29);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 17);
            this.label7.TabIndex = 76;
            this.label7.Text = "Return Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 33);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 17);
            this.label4.TabIndex = 74;
            this.label4.Text = "Requestor Name";
            // 
            // txtRequestorName
            // 
            this.txtRequestorName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequestorName.Location = new System.Drawing.Point(167, 30);
            this.txtRequestorName.Margin = new System.Windows.Forms.Padding(4);
            this.txtRequestorName.Multiline = true;
            this.txtRequestorName.Name = "txtRequestorName";
            this.txtRequestorName.ReadOnly = true;
            this.txtRequestorName.Size = new System.Drawing.Size(254, 26);
            this.txtRequestorName.TabIndex = 78;
            // 
            // txtaprovalForm
            // 
            this.txtaprovalForm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtaprovalForm.Location = new System.Drawing.Point(167, 107);
            this.txtaprovalForm.Margin = new System.Windows.Forms.Padding(4);
            this.txtaprovalForm.Multiline = true;
            this.txtaprovalForm.Name = "txtaprovalForm";
            this.txtaprovalForm.ReadOnly = true;
            this.txtaprovalForm.Size = new System.Drawing.Size(254, 26);
            this.txtaprovalForm.TabIndex = 81;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(71)))), ((int)(((byte)(158)))));
            this.btnReturn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnReturn.Location = new System.Drawing.Point(548, 97);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(122, 37);
            this.btnReturn.TabIndex = 19;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // txtBoxTagID
            // 
            this.txtBoxTagID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.txtBoxTagID.Location = new System.Drawing.Point(89, 43);
            this.txtBoxTagID.Multiline = true;
            this.txtBoxTagID.Name = "txtBoxTagID";
            this.txtBoxTagID.ReadOnly = true;
            this.txtBoxTagID.Size = new System.Drawing.Size(242, 27);
            this.txtBoxTagID.TabIndex = 2;
            this.txtBoxTagID.TextChanged += new System.EventHandler(this.txtBoxTagID_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(37, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Tag ID";
            // 
            // btnScanTagID
            // 
            this.btnScanTagID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(71)))), ((int)(((byte)(158)))));
            this.btnScanTagID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScanTagID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScanTagID.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnScanTagID.Location = new System.Drawing.Point(360, 42);
            this.btnScanTagID.Name = "btnScanTagID";
            this.btnScanTagID.Size = new System.Drawing.Size(60, 28);
            this.btnScanTagID.TabIndex = 8;
            this.btnScanTagID.Text = "Clear";
            this.btnScanTagID.UseVisualStyleBackColor = false;
            this.btnScanTagID.Click += new System.EventHandler(this.btnScanTagID_Click);
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.BorderColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Controls.Add(this.label17);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo6);
            this.guna2GroupBox1.Controls.Add(this.label12);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo5);
            this.guna2GroupBox1.Controls.Add(this.label11);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo4);
            this.guna2GroupBox1.Controls.Add(this.label5);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo3);
            this.guna2GroupBox1.Controls.Add(this.label2);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo2);
            this.guna2GroupBox1.Controls.Add(this.label18);
            this.guna2GroupBox1.Controls.Add(this.txtSourcingBranch);
            this.guna2GroupBox1.Controls.Add(this.label13);
            this.guna2GroupBox1.Controls.Add(this.txtCustomerID);
            this.guna2GroupBox1.Controls.Add(this.label6);
            this.guna2GroupBox1.Controls.Add(this.label10);
            this.guna2GroupBox1.Controls.Add(this.label9);
            this.guna2GroupBox1.Controls.Add(this.label14);
            this.guna2GroupBox1.Controls.Add(this.label15);
            this.guna2GroupBox1.Controls.Add(this.label16);
            this.guna2GroupBox1.Controls.Add(this.txtProductName);
            this.guna2GroupBox1.Controls.Add(this.txtLinkLoanACNo1);
            this.guna2GroupBox1.Controls.Add(this.txtFileLocation);
            this.guna2GroupBox1.Controls.Add(this.txtCustomerLoanNo);
            this.guna2GroupBox1.Controls.Add(this.txtCustomerName);
            this.guna2GroupBox1.Controls.Add(this.txtInwardNo);
            this.guna2GroupBox1.Controls.Add(this.txtBoxTagID);
            this.guna2GroupBox1.Controls.Add(this.label3);
            this.guna2GroupBox1.Controls.Add(this.btnScanTagID);
            this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.LightSteelBlue;
            this.guna2GroupBox1.CustomBorderThickness = new System.Windows.Forms.Padding(0, 30, 0, 0);
            this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(7, 11);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.ShadowDecoration.Parent = this.guna2GroupBox1;
            this.guna2GroupBox1.Size = new System.Drawing.Size(986, 341);
            this.guna2GroupBox1.TabIndex = 19;
            this.guna2GroupBox1.Text = "File Details";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(492, 259);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(128, 17);
            this.label17.TabIndex = 111;
            this.label17.Text = "Link Loan A/C No.6";
            // 
            // txtLinkLoanACNo6
            // 
            this.txtLinkLoanACNo6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo6.Location = new System.Drawing.Point(633, 256);
            this.txtLinkLoanACNo6.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo6.Multiline = true;
            this.txtLinkLoanACNo6.Name = "txtLinkLoanACNo6";
            this.txtLinkLoanACNo6.ReadOnly = true;
            this.txtLinkLoanACNo6.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo6.TabIndex = 112;
            this.txtLinkLoanACNo6.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(492, 227);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(128, 17);
            this.label12.TabIndex = 109;
            this.label12.Text = "Link Loan A/C No.5";
            // 
            // txtLinkLoanACNo5
            // 
            this.txtLinkLoanACNo5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo5.Location = new System.Drawing.Point(633, 222);
            this.txtLinkLoanACNo5.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo5.Multiline = true;
            this.txtLinkLoanACNo5.Name = "txtLinkLoanACNo5";
            this.txtLinkLoanACNo5.ReadOnly = true;
            this.txtLinkLoanACNo5.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo5.TabIndex = 110;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(492, 193);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(128, 17);
            this.label11.TabIndex = 107;
            this.label11.Text = "Link Loan A/C No.4";
            // 
            // txtLinkLoanACNo4
            // 
            this.txtLinkLoanACNo4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo4.Location = new System.Drawing.Point(633, 188);
            this.txtLinkLoanACNo4.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo4.Multiline = true;
            this.txtLinkLoanACNo4.Name = "txtLinkLoanACNo4";
            this.txtLinkLoanACNo4.ReadOnly = true;
            this.txtLinkLoanACNo4.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo4.TabIndex = 108;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(492, 159);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 17);
            this.label5.TabIndex = 105;
            this.label5.Text = "Link Loan A/C No.3";
            // 
            // txtLinkLoanACNo3
            // 
            this.txtLinkLoanACNo3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo3.Location = new System.Drawing.Point(633, 154);
            this.txtLinkLoanACNo3.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo3.Multiline = true;
            this.txtLinkLoanACNo3.Name = "txtLinkLoanACNo3";
            this.txtLinkLoanACNo3.ReadOnly = true;
            this.txtLinkLoanACNo3.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo3.TabIndex = 106;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(492, 125);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 17);
            this.label2.TabIndex = 103;
            this.label2.Text = "Link Loan A/C No.2";
            // 
            // txtLinkLoanACNo2
            // 
            this.txtLinkLoanACNo2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo2.Location = new System.Drawing.Point(633, 120);
            this.txtLinkLoanACNo2.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo2.Multiline = true;
            this.txtLinkLoanACNo2.Name = "txtLinkLoanACNo2";
            this.txtLinkLoanACNo2.ReadOnly = true;
            this.txtLinkLoanACNo2.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo2.TabIndex = 104;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(40, 301);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(108, 17);
            this.label18.TabIndex = 101;
            this.label18.Text = "Sourcing Branch";
            // 
            // txtSourcingBranch
            // 
            this.txtSourcingBranch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSourcingBranch.Location = new System.Drawing.Point(199, 298);
            this.txtSourcingBranch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSourcingBranch.Multiline = true;
            this.txtSourcingBranch.Name = "txtSourcingBranch";
            this.txtSourcingBranch.ReadOnly = true;
            this.txtSourcingBranch.Size = new System.Drawing.Size(254, 26);
            this.txtSourcingBranch.TabIndex = 102;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(40, 204);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(85, 17);
            this.label13.TabIndex = 100;
            this.label13.Text = "Customer ID";
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerID.Location = new System.Drawing.Point(200, 198);
            this.txtCustomerID.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustomerID.MaxLength = 9;
            this.txtCustomerID.Multiline = true;
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.ReadOnly = true;
            this.txtCustomerID.Size = new System.Drawing.Size(254, 26);
            this.txtCustomerID.TabIndex = 99;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(41, 166);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 17);
            this.label6.TabIndex = 92;
            this.label6.Text = "Customer Loan Number";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(41, 269);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 17);
            this.label10.TabIndex = 91;
            this.label10.Text = "Product Name";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(40, 239);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 17);
            this.label9.TabIndex = 87;
            this.label9.Text = "File Location";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(492, 91);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(128, 17);
            this.label14.TabIndex = 90;
            this.label14.Text = "Link Loan A/C No.1";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(41, 131);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(107, 17);
            this.label15.TabIndex = 89;
            this.label15.Text = "Customer Name";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(41, 94);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(104, 17);
            this.label16.TabIndex = 88;
            this.label16.Text = "Inward Number";
            // 
            // txtProductName
            // 
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductName.Location = new System.Drawing.Point(199, 267);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(4);
            this.txtProductName.Multiline = true;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.ReadOnly = true;
            this.txtProductName.Size = new System.Drawing.Size(254, 26);
            this.txtProductName.TabIndex = 98;
            // 
            // txtLinkLoanACNo1
            // 
            this.txtLinkLoanACNo1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLinkLoanACNo1.Location = new System.Drawing.Point(633, 86);
            this.txtLinkLoanACNo1.Margin = new System.Windows.Forms.Padding(4);
            this.txtLinkLoanACNo1.Multiline = true;
            this.txtLinkLoanACNo1.Name = "txtLinkLoanACNo1";
            this.txtLinkLoanACNo1.ReadOnly = true;
            this.txtLinkLoanACNo1.Size = new System.Drawing.Size(254, 26);
            this.txtLinkLoanACNo1.TabIndex = 97;
            // 
            // txtFileLocation
            // 
            this.txtFileLocation.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFileLocation.Location = new System.Drawing.Point(199, 233);
            this.txtFileLocation.Margin = new System.Windows.Forms.Padding(4);
            this.txtFileLocation.Multiline = true;
            this.txtFileLocation.Name = "txtFileLocation";
            this.txtFileLocation.ReadOnly = true;
            this.txtFileLocation.Size = new System.Drawing.Size(254, 26);
            this.txtFileLocation.TabIndex = 96;
            // 
            // txtCustomerLoanNo
            // 
            this.txtCustomerLoanNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerLoanNo.Location = new System.Drawing.Point(200, 161);
            this.txtCustomerLoanNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustomerLoanNo.Multiline = true;
            this.txtCustomerLoanNo.Name = "txtCustomerLoanNo";
            this.txtCustomerLoanNo.ReadOnly = true;
            this.txtCustomerLoanNo.Size = new System.Drawing.Size(254, 26);
            this.txtCustomerLoanNo.TabIndex = 95;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.Location = new System.Drawing.Point(200, 122);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustomerName.Multiline = true;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(254, 26);
            this.txtCustomerName.TabIndex = 94;
            // 
            // txtInwardNo
            // 
            this.txtInwardNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInwardNo.Location = new System.Drawing.Point(200, 88);
            this.txtInwardNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtInwardNo.Multiline = true;
            this.txtInwardNo.Name = "txtInwardNo";
            this.txtInwardNo.ReadOnly = true;
            this.txtInwardNo.Size = new System.Drawing.Size(254, 26);
            this.txtInwardNo.TabIndex = 93;
            // 
            // timerReader
            // 
            this.timerReader.Interval = 500;
            this.timerReader.Tick += new System.EventHandler(this.timerReader_Tick);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.SeaGreen;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 522);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1003, 22);
            this.statusStrip1.TabIndex = 48;
            this.statusStrip1.Text = "Reader Not Connected";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.Yellow;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(127, 17);
            this.toolStripStatusLabel1.Text = "Reader Not Connected";
            // 
            // FileReturn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 544);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.guna2GroupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FileReturn";
            this.Text = "File Revault";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FileReturn_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FileReturn_FormClosed);
            this.Load += new System.EventHandler(this.FileReturn_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.TextBox txtBoxTagID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnScanTagID;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRequestorName;
        private System.Windows.Forms.TextBox txtaprovalForm;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtLinkLoanACNo6;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtLinkLoanACNo5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtLinkLoanACNo4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtLinkLoanACNo3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLinkLoanACNo2;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtSourcingBranch;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtLinkLoanACNo1;
        private System.Windows.Forms.TextBox txtFileLocation;
        private System.Windows.Forms.TextBox txtCustomerLoanNo;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtInwardNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReturnDate1;
        private System.Windows.Forms.TextBox txtRetrievalDate;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.DateTimePicker dteReturnDate;
        public System.Windows.Forms.Timer timerReader;
    }
}