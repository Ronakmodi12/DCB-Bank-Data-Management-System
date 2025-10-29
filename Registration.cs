using RBI_DataEntry;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReaderB;


namespace DCB_Bank
{
    public partial class Registration : Form
    {
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        public DataGridViewRow dgvr;
       private int fOpenComIndex;
       private int fCmdRet = 30;
       private byte fComAdr = 0xff;
       private int frmcomportindex;
       private bool fAppClosed;
       private int ferrorcode;
       private byte fBaud;
       private double fdminfre;
       private double fdmaxfre;
       private byte Maskadr;
       private byte MaskLen;
        private byte MaskFlag;
        private byte[] fPassWord = new byte[4];
        byte WordPtr, ENum;
        TextBox Edit_CmdComAddr = new TextBox();
        ComboBox ComboBox_COM = new ComboBox();
        ComboBox ComboBox_baud2 = new ComboBox();
        public static bool ComOpen = false;
        private string strWriteValue;
        private TextBox textbox2 = new TextBox();
        private bool lWrite;
        private bool lWriteTag = false;
        private string strIVValue1;
        private TextBox maskadr_textbox = new TextBox();
        private TextBox maskLen_textBox = new TextBox();
        private string TagID;
        private TextBox Edit_WordPtr = new TextBox();
        public bool fIsInventoryScan;
        string strTag = "";

        public static string Name = "";

        public Registration()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            fOpenComIndex = -1;
            fComAdr = 0;
            ferrorcode = -1;
            fBaud = 5;
            ComboBox_COM.Items.Clear();
            ComboBox_COM.Items.Add(" AUTO");
            for (int i = 1; i < 13; i++)
                ComboBox_COM.Items.Add(" COM" + Convert.ToString(i));
            ComboBox_COM.SelectedIndex = 0;
            ComboBox_baud2.Items.Add("9600bps");
            ComboBox_baud2.Items.Add("19200bps");
            ComboBox_baud2.Items.Add("38400bps");
            ComboBox_baud2.Items.Add("57600bps");
            ComboBox_baud2.Items.Add("115200bps");
            ComboBox_baud2.SelectedIndex = 3;

            ConnectReader107();
            guna2Panel1.Visible = false;
            label21.Visible = false;
            GetInformation(strTag);

            if (dgvr == null)
            {
                btnSave.Text = "Save";
            }
            else
            {
                btnClear.Text = "Delete";
                btnSave.Text = "Update";
                txtInwardNo.Text = dgvr.Cells[0].Value.ToString();
                txtCustomerName.Text = dgvr.Cells[1].Value.ToString();
                txtCustomerID.Text = dgvr.Cells[3].Value.ToString();
                txtCustomerLoanNo.Text = dgvr.Cells[2].Value.ToString();
                cmbFileLocation.Text = dgvr.Cells[4].Value.ToString();
                txtProductName.Text = dgvr.Cells[11].Value.ToString();
                txtSourcingBranch.Text = dgvr.Cells[12].Value.ToString();
                txtLinkLoanACNo1.Text = dgvr.Cells[5].Value.ToString();
                txtLinkLoanACNo2.Text = dgvr.Cells[6].Value.ToString();
                txtLinkLoanACNo3.Text = dgvr.Cells[7].Value.ToString();
                txtLinkLoanACNo4.Text = dgvr.Cells[8].Value.ToString();
                txtLinkLoanACNo5.Text = dgvr.Cells[9].Value.ToString();
                txtLinkLoanACNo6.Text = dgvr.Cells[10].Value.ToString();
                
                txtTagID.Text = dgvr.Cells[13].Value.ToString();
                
              
            }
            this.SetDesktopLocation(300, 120);
            return;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        public void DissconnectReader()
        {
            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
        }

        private void UpdateRegisterData()
        {

            string str1 = "Select * from tbl_Registration Where TagID = '" + txtTagID.Text + "'";
            DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];
            if (this.mgr.ExecuteQuery(str1, "GetData").Tables[0].Rows.Count > 0)
            {
                txtInwardNo.Text = dt.Rows[0]["InwardNumber"].ToString();
                txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                txtCustomerLoanNo.Text = dt.Rows[0]["CustomerLoan_No"].ToString();
                txtCustomerID.Text = dt.Rows[0]["CustomerID"].ToString();
                cmbFileLocation.Text = dt.Rows[0]["FileLocation"].ToString();
                txtLinkLoanACNo1.Text = dt.Rows[0]["LinkLoan_Account_No1"].ToString();
                txtLinkLoanACNo2.Text = dt.Rows[0]["LinkLoan_Account_No2"].ToString();
                txtLinkLoanACNo3.Text = dt.Rows[0]["LinkLoan_Account_No3"].ToString();
                txtLinkLoanACNo4.Text = dt.Rows[0]["LinkLoan_Account_No4"].ToString();
                txtLinkLoanACNo5.Text = dt.Rows[0]["LinkLoan_Account_No5"].ToString();
                txtLinkLoanACNo6.Text = dt.Rows[0]["LinkLoan_Account_No6"].ToString();
                txtProductName.Text = dt.Rows[0]["ProductName"].ToString();
                txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();
                txtRackLocation.Text = dt.Rows[0]["RackLocation"].ToString();
                btnSave.Text = "Update";
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.txtInwardNo.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Inward no.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.txtInwardNo.Focus();
            }
            else if(txtTagID.Text.Trim()=="")
            {
                MessageBox.Show("Please Enter TagID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
                
            }
            else if (txtCustomerID.TextLength < 9)
            {
                MessageBox.Show("Cust.Id is Less then 9 digit \n Enter 9 digit customerID..", "Customer ID", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else if (txtCustomerName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Customer Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else if (txtCustomerLoanNo.TextLength < 14)
            {
                MessageBox.Show("Enter Min 14 and Max 15 digit Customer Loan No.", "Customer Loan No.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
           else if (cmbFileLocation.Text == "")
            {
                MessageBox.Show("Please Select File Location..", "Failed..", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            
            if (txtInwardNo.Text != "")
            {
                if (this.btnSave.Text == "Save")
                {
                    try
                    {
                        Manager manager = this.mgr;

                        string query = "INSERT INTO tbl_Registration(InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedBy,CreatedDate,RackLocation)VALUES('" + txtInwardNo.Text.Trim() + "','" + txtCustomerName.Text.Trim() + "','" + txtCustomerLoanNo.Text.Trim() + "','" + txtCustomerID.Text.Trim() + "','" + cmbFileLocation.Text.Trim() + "','" + txtLinkLoanACNo1.Text.Trim() + "','" + txtLinkLoanACNo2.Text.Trim() + "','" + txtLinkLoanACNo3.Text.Trim() + "','" + txtLinkLoanACNo4.Text.Trim() + "','" + txtLinkLoanACNo5.Text.Trim() + "','" + txtLinkLoanACNo6.Text.Trim() + "','" + txtProductName.Text.Trim() + "','" + txtSourcingBranch.Text.Trim() + "','" + txtTagID.Text.Trim() + "',' ',getdate(),'" + txtRackLocation.Text.Trim() + "')";
                        manager.ExecuteQuery(query, "InsertData");

                        PublicClass.Location = this.cmbFileLocation.Text;
                        MessageBox.Show(string.Concat("Inward No. ", this.txtInwardNo.Text.Trim(), ". Successfully saved."), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        Clearall();
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Inward No. already Exists...!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Logging.WriteToLog("Inward No. already Exists...!");
                    }

                }
                else if (this.btnSave.Text == "Update")
                {
                    DialogResult result = MessageBox.Show("Do you want to Update the Register Data..?", "Information", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        string query = "UPDATE tbl_Registration SET  customerName='" + txtCustomerName.Text.Trim() + "',customerLoan_No='" + txtCustomerLoanNo.Text.Trim() + "',CustomerID='" + txtCustomerID.Text.Trim() + "',LinkLoan_Account_No1='" + txtLinkLoanACNo1.Text.Trim() + "',LinkLoan_Account_No2='" + txtLinkLoanACNo2.Text.Trim() + "',LinkLoan_Account_No3='" + txtLinkLoanACNo3.Text.Trim() + "',LinkLoan_Account_No4='" + txtLinkLoanACNo4.Text.Trim() + "',LinkLoan_Account_No5='" + txtLinkLoanACNo5.Text.Trim() + "',LinkLoan_Account_No6='" + txtLinkLoanACNo6.Text.Trim() + "',ProductName='" + txtProductName.Text.Trim() + "',FileLocation='" + cmbFileLocation.Text + "',SourcingBranch='" + txtSourcingBranch.Text.Trim() + "',RackLocation='" + txtRackLocation.Text.Trim() + "' where InwardNumber='" + txtInwardNo.Text.Trim() + "';";
                        this.mgr.ExecuteQuery(query, "UpdateInfo");
                        if (txtInwardNo.Modified)
                        {
                            MessageBox.Show("Inward Number can not update..", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        }
                        else
                        {
                            MessageBox.Show(string.Concat("Inward No. ", this.txtInwardNo.Text.Trim(), ". Successfully updated."), "Updated", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                }
            }
            
      }

        private void txtInwardNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) ? false : e.KeyChar != '.'))
            {
                e.Handled = true;
                label12.Text = "(Only Numbers Accepted)";
                 
            }
            else
            {

                label12.Visible = false;
                
            }
            return;
        }

        private void Clearall()
        {
            txtInwardNo.Clear();
            txtCustomerName.Clear();
            txtCustomerLoanNo.Clear();
            txtCustomerID.Clear();
            txtLinkLoanACNo6.Clear();
            txtLinkLoanACNo5.Clear();
            txtLinkLoanACNo4.Clear();
            txtLinkLoanACNo3.Clear();
            txtLinkLoanACNo2.Clear();
            txtLinkLoanACNo1.Clear();
            txtProductName.Clear();
            txtSourcingBranch.Clear();
            txtTagID.Clear();

            txtRackLocation.Clear();
            cmbFileLocation.SelectedValue = -1;

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
             
            if (this.btnClear.Text == "Delete")
            {
                Manager manager = this.mgr;
                string query = "DELETE FROM tbl_Registration where InwardNumber = '"+txtInwardNo.Text.Trim()+"'";
                this.mgr.ExecuteQuery(query, "UpdateInfo");
                MessageBox.Show("File information Delete successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                Clearall();
            }
            else if((this.btnClear.Text == "Clear"))
            {
                Clearall();
            }
                 

        }

        private void ConnectReader107()
        {
            int port = 0;
            int openresult;
            openresult = 30;
            Cursor = Cursors.WaitCursor;
            Edit_CmdComAddr.Text = "FF";
            fComAdr = Convert.ToByte(Edit_CmdComAddr.Text, 16);
            try
            {
                if (ComboBox_COM.SelectedIndex == 0)//Auto
                {
                    fBaud = Convert.ToByte(ComboBox_baud2.SelectedIndex);
                    if (fBaud > 2)
                    {
                        fBaud = Convert.ToByte(fBaud + 2);
                    }
                    openresult = StaticClassReaderB.AutoOpenComPort(ref port, ref fComAdr, fBaud, ref frmcomportindex);
                    fOpenComIndex = frmcomportindex;
                    if (openresult == 0)
                    {
                        ComOpen = true;
                        if ((fCmdRet == 0x35) | (fCmdRet == 0x30))
                        {
                            MessageBox.Show("Serial Communication Error or Occupied", "Information");
                            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
                            ComOpen = false;
                        }
                        else
                        {
                            toolStripStatusLabel1.Text = "Reader Connected";
                            // MessageBox.Show("Reader 107 Connected \nClick OK");
                           
                        }
                        return;
                    }
                    else
                    {

                        toolStripStatusLabel1.Text = "Reader Not Connected";
                       // MessageBox.Show("Reader Not 107 Connected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            return;

        }

        private string ByteArrayToHexString(byte[] data)
        {
            StringBuilder stringBuilder = new StringBuilder((int)data.Length * 3);
            byte[] numArray = data;
            for (int i = 0; i < (int)numArray.Length; i++)
            {
                byte num = numArray[i];
                stringBuilder.Append(Convert.ToString(num, 16).PadLeft(2, '0'));
            }
            return stringBuilder.ToString().ToUpper();
        }
        string EPC;
        string str1;
        public string GetRFIDTagID()
        {
            TagID = "";
            int num = 0;
            int num1 = 0;
            byte[] numArray = new byte[5000];
            byte num2 = 0;
            byte num3 = 0;
            byte num4 = 0;
            ListViewItem listViewItem = new ListViewItem();
            fCmdRet = StaticClassReaderB.Inventory_G2(ref fComAdr, num2, num3, num4, numArray, ref num1, ref num, frmcomportindex);
            if (fCmdRet == 1 | fCmdRet == 2 | fCmdRet == 3 | fCmdRet == 4 | fCmdRet == 251)
            {
                byte[] numArray1 = new byte[num1];
                Array.Copy(numArray, 1, numArray1, 0, num1);
                string tag = this.ByteArrayToHexString(numArray1);
                if (tag.Length > 24)
                {
                    this.TagID = tag.Substring(0, 24);
                   // EPC = TagID;
                    //str1 = EPC.Substring(4, 20);
                }
                else
                {
                    this.TagID = tag;
                }

            }
            return this.TagID;
        }
         
       
        private void GetInformation(string str)
        {
            string hex1;
            int length;
            int i;

            str = "";
            str = string.Concat(str, "B4");
            
            this.strWriteValue = string.Concat(str);
            textbox2.Text = strWriteValue;
        }
        private void WriteTagValue()
        {
            try
            {
                this.lWrite = false;
                if ((this.strWriteValue == "" ? true : this.strWriteValue == null))
                {
                    MessageBox.Show("Search again or RFID Tag Not Found");
                }
                else
                {
                    this.strIVValue1 = "";
                    string str = "";
                    int length = 128 - this.strWriteValue.Length;
                    for (int i = 0; i < 2; i++)
                    {
                        str = string.Concat(str, "0");
                    }
                    this.strIVValue1 = string.Concat(this.strWriteValue, str);
                    if (this.WriteDatFileDataInTag(this.strIVValue1))
                    {
                        this.textbox2.Text = this.strIVValue1;
                        this.strIVValue1 = "";
                        this.strWriteValue = "";
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Scan Again..!");
            }
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            string strTag = GetRFIDTagID();
            if (strTag.Length==24)
            {
                WriteTagValue();
                txtTagID.Text = strTag.Substring(4, 20);
                UpdateRegisterData();
            }

        }

        private void advancedDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtCustomerID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) ? false : e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        private byte[] HexStringToByteArray(string s)
        {
            s = s.Replace(" ", "");
            byte[] num = new byte[s.Length / 2];
            for (int i = 0; i < s.Length; i = i + 2)
            {
                num[i / 2] = Convert.ToByte(s.Substring(i, 2), 16);
            }
            return num;
        }

      
        private bool WriteDatFileDataInTag(string p)
        {
            bool flag;
            byte Mem = 0;
            byte num1 = 0;
            byte EPClength = 0;
            byte Writedatalen = 0;
            int WrittenDataNum = 0;
            this.MaskFlag = 0;
            this.maskadr_textbox.Text = "00";
            this.maskLen_textBox.Text = "00";
            byte[] numArray = new byte[320];
            byte[] numArray1 = new byte[230];
            if ((this.maskadr_textbox.Text == "" ? false : !(this.maskLen_textBox.Text == "")))
            {
                Maskadr = Convert.ToByte(this.maskadr_textbox.Text, 16);
                MaskLen = Convert.ToByte(this.maskLen_textBox.Text, 16);
                string str = TagID;
              //  string str = strTag;

                byte ENum = Convert.ToByte(str.Length / 4);
                EPClength = Convert.ToByte(ENum * 2);
                byte[] EPC = new byte[ENum];
                EPC = this.HexStringToByteArray(str);
                Mem = 1;
                this.Edit_WordPtr.Text = "02";
                string str1 = p;
                this.textbox2.Text = "1";
                byte WordPtr = Convert.ToByte(this.Edit_WordPtr.Text, 16);
                Convert.ToByte(this.textbox2.Text);
                this.fPassWord = this.HexStringToByteArray("00000000");
                num1 = Convert.ToByte(str1.Length / 4);
                byte[] Writedata = new byte[num1 * 2];
                Writedata = this.HexStringToByteArray(str1);
                Writedatalen = Convert.ToByte(num1 * 2);
                int num7 = 0;
                while (!this.lWrite)
                {
                    fCmdRet = StaticClassReaderB.WriteCard_G2(ref fComAdr, EPC, Mem, WordPtr, Writedatalen, Writedata, this.fPassWord, Maskadr, MaskLen, this.MaskFlag, WrittenDataNum, EPClength, ref ferrorcode, frmcomportindex);
                    if (fCmdRet != 0)
                    {
                        if (num7 == 25)
                        {
                            this.lWrite = true;
                            MessageBox.Show("Tag Does not Write, so write again");
                            this.lWriteTag = false;
                            str1 = "";
                        }
                        num7++;
                    }
                    else
                    {
                        this.lWrite = true;
                        //MessageBox.Show("Tag Write Successfully");
                        this.lWriteTag = true;
                        //this.txtuid.Text = "";
                        str1 = "";
                        //txtsqlsno.Text = "";
                        //clear();
                    }
                }
                flag = this.lWriteTag;
            }
            else
            {
                this.fIsInventoryScan = false;
                flag = this.lWriteTag;
            }
            return flag;
        }
        private void Registration_FormClosing(object sender, FormClosingEventArgs e)
        {
            DissconnectReader();
           
        }
        private void Registration_FormClosed(object sender, FormClosedEventArgs e)
        {
            StaticClassReaderB.CloseSpecComPort(frmcomportindex);

        }

        private void txtCustomerLoanNo_Leave(object sender, EventArgs e)
        {
            //if (txtCustomerLoanNo.Text.Length < 14)
            //{
            //    guna2Panel1.Visible = true;
            //    label21.Visible = true;
            //    label21.ForeColor = Color.Red;
            //    label21.Text = "**Enter minimum 14 digits in Customer Loan No.";
            //    return;
            //}
            //guna2Panel1.Visible = false;
            //label21.Visible = false;
        }

        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsControl(e.KeyChar) != true && Char.IsNumber(e.KeyChar) == true)
            {
                guna2Panel1.Visible = true;
                label21.Visible = true;
                label21.ForeColor = Color.Red;
                e.Handled = true;
                label21.Text="This textbox accepts only alphabetical characters";
                return;
            }
            guna2Panel1.Visible = false;
            label21.Visible = false;
        }

        private void txtInwardNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void txtTagID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCustomerID_Leave(object sender, EventArgs e)
        {
            //if (txtCustomerLoanNo.Text.Length < 9)
            //{
            //    guna2Panel1.Visible = true;
            //    label21.Visible = true;
            //    label21.ForeColor = Color.Red;
            //    label21.Text = "**Enter minimum 9 digits in Customer ID";
            //    return;
            //}
            //guna2Panel1.Visible = false;
            //label21.Visible = false;
        }
    }
}

